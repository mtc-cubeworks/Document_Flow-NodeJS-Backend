import { supabase } from '../lib/supabase';
import { RequisitionSlip, RequestItem, ApprovalRecord, ApprovalAction } from '../types';

export async function createRequisitionSlip(data: {
  purpose: string;
  department_id: string;
  items: Omit<RequestItem, 'id' | 'requisition_slip_id' | 'created_at'>[];
}) {
  const { data: { user } } = await supabase.auth.getUser();
  if (!user) throw new Error('Not authenticated');

  const requisitionNumber = `RS-${Date.now()}`;

  const { data: requisition, error: reqError } = await supabase
    .from('requisition_slips')
    .insert([
      {
        requisition_number: requisitionNumber,
        requester_id: user.id,
        department_id: data.department_id,
        purpose: data.purpose,
        status: 'DRAFT',
      },
    ])
    .select()
    .single();

  if (reqError) throw reqError;

  if (data.items.length > 0) {
    const items = data.items.map((item) => ({
      ...item,
      requisition_slip_id: requisition.id,
    }));

    const { error: itemsError } = await supabase.from('request_items').insert(items);
    if (itemsError) throw itemsError;
  }

  return requisition;
}

export async function getRequisitionSlips() {
  const { data, error } = await supabase
    .from('requisition_slips')
    .select(
      `
      *,
      requester:users!requester_id(*),
      department:departments!requisition_slips_department_id_fkey(*),
      items:request_items(*)
    `
    )
    .order('created_at', { ascending: false });

  if (error) throw error;
  return data as RequisitionSlip[];
}

export async function getRequisitionSlip(id: string) {
  const { data, error } = await supabase
    .from('requisition_slips')
    .select(
      `
      *,
      requester:users!requester_id(*),
      department:departments!requisition_slips_department_id_fkey(*),
      items:request_items(*)
    `
    )
    .eq('id', id)
    .single();

  if (error) throw error;
  return data as RequisitionSlip;
}

export async function updateRequisitionSlip(
  id: string,
  data: Partial<RequisitionSlip>
) {
  const { data: updated, error } = await supabase
    .from('requisition_slips')
    .update(data)
    .eq('id', id)
    .select()
    .single();

  if (error) throw error;
  return updated;
}

export async function submitRequisitionSlip(id: string) {
  const { data, error } = await supabase
    .from('requisition_slips')
    .update({ status: 'SUBMITTED', current_approval_level: 1 })
    .eq('id', id)
    .select()
    .single();

  if (error) throw error;

  await createApprovalRecord({
    entity_type: 'REQUISITION_SLIP',
    entity_id: id,
    action: 'SUBMITTED',
    level: 0,
    comments: 'Requisition submitted for approval',
  });

  return data;
}

export async function approveRequisition(
  id: string,
  comments: string = ''
) {
  const { data: { user } } = await supabase.auth.getUser();
  if (!user) throw new Error('Not authenticated');

  const { data: requisition, error: fetchError } = await supabase
    .from('requisition_slips')
    .select('current_approval_level')
    .eq('id', id)
    .single();

  if (fetchError) throw fetchError;

  const { data, error } = await supabase
    .from('requisition_slips')
    .update({
      status: 'APPROVED',
      current_approval_level: requisition.current_approval_level + 1,
    })
    .eq('id', id)
    .select()
    .single();

  if (error) throw error;

  await createApprovalRecord({
    entity_type: 'REQUISITION_SLIP',
    entity_id: id,
    action: 'APPROVED',
    level: requisition.current_approval_level,
    comments,
  });

  return data;
}

export async function rejectRequisition(
  id: string,
  comments: string
) {
  const { data: { user } } = await supabase.auth.getUser();
  if (!user) throw new Error('Not authenticated');

  const { data: requisition, error: fetchError } = await supabase
    .from('requisition_slips')
    .select('current_approval_level')
    .eq('id', id)
    .single();

  if (fetchError) throw fetchError;

  const { data, error } = await supabase
    .from('requisition_slips')
    .update({ status: 'REJECTED' })
    .eq('id', id)
    .select()
    .single();

  if (error) throw error;

  await createApprovalRecord({
    entity_type: 'REQUISITION_SLIP',
    entity_id: id,
    action: 'REJECTED',
    level: requisition.current_approval_level,
    comments,
  });

  return data;
}

export async function getApprovalHistory(
  entityType: 'REQUISITION_SLIP' | 'REQUISITION_FOR_PAYMENT' | 'OTHER_REQUEST',
  entityId: string
) {
  const { data, error } = await supabase
    .from('approval_records')
    .select('*, approver:users!approver_id(*)')
    .eq('entity_type', entityType)
    .eq('entity_id', entityId)
    .order('timestamp', { ascending: false });

  if (error) throw error;
  return data as ApprovalRecord[];
}

async function createApprovalRecord(data: {
  entity_type: 'REQUISITION_SLIP' | 'REQUISITION_FOR_PAYMENT' | 'OTHER_REQUEST';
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
      ...data,
    },
  ]);

  if (error) throw error;
}
