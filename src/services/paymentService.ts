import { supabase } from '../lib/supabase';
import { RequisitionForPayment, CheckVoucher, Check, ApprovalAction } from '../types';

export async function createRequisitionForPayment(data: {
  payee_name: string;
  payee_details: string;
  amount: number;
  purpose: string;
  category: string;
  department_id: string;
}) {
  const { data: { user } } = await supabase.auth.getUser();
  if (!user) throw new Error('Not authenticated');

  const rfpNumber = `RFP-${Date.now()}`;

  const { data: rfp, error } = await supabase
    .from('requisitions_for_payment')
    .insert([
      {
        rfp_number: rfpNumber,
        requester_id: user.id,
        department_id: data.department_id,
        payee_name: data.payee_name,
        payee_details: data.payee_details,
        amount: data.amount,
        purpose: data.purpose,
        category: data.category,
        status: 'DRAFT',
      },
    ])
    .select()
    .single();

  if (error) throw error;
  return rfp;
}

export async function getRequisitionsForPayment() {
  const { data, error } = await supabase
    .from('requisitions_for_payment')
    .select(
      `
      *,
      requester:users!requester_id(*),
      department:departments!requisitions_for_payment_department_id_fkey(*)
    `
    )
    .order('created_at', { ascending: false });

  if (error) throw error;
  return data as RequisitionForPayment[];
}

export async function getRequisitionForPayment(id: string) {
  const { data, error } = await supabase
    .from('requisitions_for_payment')
    .select(
      `
      *,
      requester:users!requester_id(*),
      department:departments!requisitions_for_payment_department_id_fkey(*)
    `
    )
    .eq('id', id)
    .single();

  if (error) throw error;
  return data as RequisitionForPayment;
}

export async function submitRequisitionForPayment(id: string) {
  const { data, error } = await supabase
    .from('requisitions_for_payment')
    .update({ status: 'SUBMITTED', current_approval_level: 1 })
    .eq('id', id)
    .select()
    .single();

  if (error) throw error;

  await createPaymentApprovalRecord({
    entity_id: id,
    action: 'SUBMITTED',
    level: 0,
    comments: 'Payment request submitted for approval',
  });

  return data;
}

export async function approvePaymentRequest(
  id: string,
  comments: string = ''
) {
  const { data: rfp, error: fetchError } = await supabase
    .from('requisitions_for_payment')
    .select('current_approval_level')
    .eq('id', id)
    .single();

  if (fetchError) throw fetchError;

  const { data, error } = await supabase
    .from('requisitions_for_payment')
    .update({
      status: 'APPROVED',
      current_approval_level: rfp.current_approval_level + 1,
    })
    .eq('id', id)
    .select()
    .single();

  if (error) throw error;

  await createPaymentApprovalRecord({
    entity_id: id,
    action: 'APPROVED',
    level: rfp.current_approval_level,
    comments,
  });

  return data;
}

export async function rejectPaymentRequest(
  id: string,
  comments: string
) {
  const { data: rfp, error: fetchError } = await supabase
    .from('requisitions_for_payment')
    .select('current_approval_level')
    .eq('id', id)
    .single();

  if (fetchError) throw fetchError;

  const { data, error } = await supabase
    .from('requisitions_for_payment')
    .update({ status: 'REJECTED' })
    .eq('id', id)
    .select()
    .single();

  if (error) throw error;

  await createPaymentApprovalRecord({
    entity_id: id,
    action: 'REJECTED',
    level: rfp.current_approval_level,
    comments,
  });

  return data;
}

export async function createCheckVoucher(rfpId: string) {
  const { data: { user } } = await supabase.auth.getUser();
  if (!user) throw new Error('Not authenticated');

  const { data: rfp, error: rfpError } = await supabase
    .from('requisitions_for_payment')
    .select('*')
    .eq('id', rfpId)
    .single();

  if (rfpError) throw rfpError;

  const cvNumber = `CV-${Date.now()}`;

  const { data: cv, error } = await supabase
    .from('check_vouchers')
    .insert([
      {
        cv_number: cvNumber,
        rfp_id: rfpId,
        amount: rfp.amount,
        prepared_by_id: user.id,
        status: 'GENERATED',
      },
    ])
    .select()
    .single();

  if (error) throw error;

  await supabase
    .from('requisitions_for_payment')
    .update({ status: 'CV_GENERATED' })
    .eq('id', rfpId);

  return cv;
}

export async function getCheckVouchers() {
  const { data, error } = await supabase
    .from('check_vouchers')
    .select(
      `
      *,
      rfp:requisitions_for_payment(*),
      prepared_by:users!prepared_by_id(*),
      checked_by:users!checked_by_id(*),
      approved_by:users!approved_by_id(*)
    `
    )
    .order('created_at', { ascending: false });

  if (error) throw error;
  return data as CheckVoucher[];
}

export async function verifyCheckVoucher(id: string) {
  const { data: { user } } = await supabase.auth.getUser();
  if (!user) throw new Error('Not authenticated');

  const { data, error } = await supabase
    .from('check_vouchers')
    .update({
      status: 'VERIFIED',
      checked_by_id: user.id,
    })
    .eq('id', id)
    .select()
    .single();

  if (error) throw error;
  return data;
}

export async function approveCheckVoucher(id: string) {
  const { data: { user } } = await supabase.auth.getUser();
  if (!user) throw new Error('Not authenticated');

  const { data, error } = await supabase
    .from('check_vouchers')
    .update({
      status: 'APPROVED',
      approved_by_id: user.id,
    })
    .eq('id', id)
    .select()
    .single();

  if (error) throw error;
  return data;
}

export async function issueCheck(cvId: string, bankAccountId: string) {
  const { data: cv, error: cvError } = await supabase
    .from('check_vouchers')
    .select('*, rfp:requisitions_for_payment(*)')
    .eq('id', cvId)
    .single();

  if (cvError) throw cvError;

  const checkNumber = `CHK-${Date.now()}`;

  const { data: check, error } = await supabase
    .from('checks')
    .insert([
      {
        check_number: checkNumber,
        check_voucher_id: cvId,
        payee: cv.rfp.payee_name,
        amount: cv.amount,
        bank_account_id: bankAccountId,
        status: 'ISSUED',
      },
    ])
    .select()
    .single();

  if (error) throw error;

  await supabase
    .from('requisitions_for_payment')
    .update({
      status: 'CHECK_ISSUED',
      check_number: checkNumber,
    })
    .eq('id', cv.rfp_id);

  return check;
}

export async function getChecks() {
  const { data, error } = await supabase
    .from('checks')
    .select(
      `
      *,
      check_voucher:check_vouchers(*),
      bank_account:bank_accounts(*),
      disbursed_by:users!disbursed_by_id(*)
    `
    )
    .order('created_at', { ascending: false });

  if (error) throw error;
  return data as Check[];
}

export async function disburseCheck(
  id: string,
  receivedBy: string
) {
  const { data: { user } } = await supabase.auth.getUser();
  if (!user) throw new Error('Not authenticated');

  const { data, error } = await supabase
    .from('checks')
    .update({
      status: 'DISBURSED',
      disbursed_by_id: user.id,
      received_by: receivedBy,
      received_date: new Date().toISOString().split('T')[0],
    })
    .eq('id', id)
    .select()
    .single();

  if (error) throw error;

  const { data: check } = await supabase
    .from('checks')
    .select('check_voucher:check_vouchers(rfp_id)')
    .eq('id', id)
    .single();

  if (check?.check_voucher?.rfp_id) {
    await supabase
      .from('requisitions_for_payment')
      .update({ status: 'DISBURSED' })
      .eq('id', check.check_voucher.rfp_id);
  }

  return data;
}

async function createPaymentApprovalRecord(data: {
  entity_id: string;
  action: ApprovalAction;
  level: number;
  comments: string;
}) {
  const { data: { user } } = await supabase.auth.getUser();
  if (!user) throw new Error('Not authenticated');

  const { error } = await supabase.from('approval_records').insert([
    {
      approver_id: user.id,
      entity_type: 'REQUISITION_FOR_PAYMENT',
      ...data,
    },
  ]);

  if (error) throw error;
}
