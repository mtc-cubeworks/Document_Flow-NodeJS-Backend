/*
  # Document Flow System Database Schema

  ## Overview
  Complete database schema for managing requisition slips, payment requests, check vouchers, 
  checks, and various other requests with multi-level approval workflows.

  ## New Tables

  ### Core User Management
  - `departments` - Organization departments with budget tracking
  - `users` - Extended user profiles with department and role information
  - `approvers` - Approval authority configuration with limits and delegation
  - `bank_accounts` - Bank account information for check issuance

  ### Document Management
  - `documents` - File attachments and supporting documents
  - `approval_records` - Audit trail of all approval actions

  ### Requisition System
  - `requisition_slips` - Purchase and service requisitions
  - `request_items` - Line items for requisitions

  ### Payment System
  - `requisitions_for_payment` - Payment requests with supporting documents
  - `check_vouchers` - Check vouchers generated from approved payments
  - `checks` - Issued checks with disbursement tracking

  ### Other Requests
  - `other_requests` - General request management system

  ## Security
  - RLS enabled on all tables
  - Policies enforce user authentication and authorization
  - Row-level access control based on department and role
  - Audit trail maintained for all approvals

  ## Notes
  - Uses UUID primary keys for all entities
  - Comprehensive timestamp tracking (created_at, updated_at)
  - Status enums for workflow management
  - Foreign key constraints ensure referential integrity
*/

-- Enable UUID extension
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";

-- =====================
-- DEPARTMENTS
-- =====================
CREATE TABLE IF NOT EXISTS departments (
  id uuid PRIMARY KEY DEFAULT uuid_generate_v4(),
  department_code text UNIQUE NOT NULL,
  department_name text NOT NULL,
  head_of_department_id uuid,
  cost_center text NOT NULL DEFAULT '',
  budget_limit decimal(15,2) DEFAULT 0,
  created_at timestamptz DEFAULT now(),
  updated_at timestamptz DEFAULT now()
);

ALTER TABLE departments ENABLE ROW LEVEL SECURITY;

CREATE POLICY "Users can view all departments"
  ON departments FOR SELECT
  TO authenticated
  USING (true);

CREATE POLICY "System admins can manage departments"
  ON departments FOR ALL
  TO authenticated
  USING (
    EXISTS (
      SELECT 1 FROM auth.users
      WHERE auth.uid() = auth.users.id
      AND auth.users.raw_user_meta_data->>'role' = 'SYSTEM_ADMIN'
    )
  );

-- =====================
-- USERS (Extended Profile)
-- =====================
CREATE TABLE IF NOT EXISTS users (
  id uuid PRIMARY KEY REFERENCES auth.users(id) ON DELETE CASCADE,
  employee_id text UNIQUE NOT NULL,
  first_name text NOT NULL,
  last_name text NOT NULL,
  email text UNIQUE NOT NULL,
  department_id uuid REFERENCES departments(id),
  position text NOT NULL DEFAULT '',
  role text NOT NULL DEFAULT 'REQUESTER' CHECK (role IN ('REQUESTER', 'APPROVER', 'FINANCE_STAFF', 'ACCOUNTING_HEAD', 'DEPARTMENT_HEAD', 'ADMIN', 'SYSTEM_ADMIN')),
  is_active boolean DEFAULT true,
  created_at timestamptz DEFAULT now(),
  updated_at timestamptz DEFAULT now()
);

ALTER TABLE users ENABLE ROW LEVEL SECURITY;

CREATE POLICY "Users can view their own profile"
  ON users FOR SELECT
  TO authenticated
  USING (auth.uid() = id);

CREATE POLICY "Users can view profiles in their department"
  ON users FOR SELECT
  TO authenticated
  USING (
    department_id IN (
      SELECT department_id FROM users WHERE id = auth.uid()
    )
  );

CREATE POLICY "Users can update their own profile"
  ON users FOR UPDATE
  TO authenticated
  USING (auth.uid() = id)
  WITH CHECK (auth.uid() = id);

CREATE POLICY "Admins can manage all users"
  ON users FOR ALL
  TO authenticated
  USING (
    EXISTS (
      SELECT 1 FROM users
      WHERE id = auth.uid()
      AND role IN ('ADMIN', 'SYSTEM_ADMIN')
    )
  );

-- Update departments foreign key
ALTER TABLE departments
  DROP CONSTRAINT IF EXISTS departments_head_of_department_id_fkey;

ALTER TABLE departments
  ADD CONSTRAINT departments_head_of_department_id_fkey
  FOREIGN KEY (head_of_department_id) REFERENCES users(id);

-- =====================
-- APPROVERS
-- =====================
CREATE TABLE IF NOT EXISTS approvers (
  id uuid PRIMARY KEY DEFAULT uuid_generate_v4(),
  user_id uuid NOT NULL REFERENCES users(id) ON DELETE CASCADE,
  level integer NOT NULL DEFAULT 1,
  approval_limit decimal(15,2) DEFAULT 0,
  can_approve_requisitions boolean DEFAULT true,
  can_approve_payments boolean DEFAULT true,
  delegate_to_id uuid REFERENCES users(id),
  created_at timestamptz DEFAULT now(),
  updated_at timestamptz DEFAULT now(),
  UNIQUE(user_id, level)
);

ALTER TABLE approvers ENABLE ROW LEVEL SECURITY;

CREATE POLICY "Users can view approver information"
  ON approvers FOR SELECT
  TO authenticated
  USING (true);

CREATE POLICY "Admins can manage approvers"
  ON approvers FOR ALL
  TO authenticated
  USING (
    EXISTS (
      SELECT 1 FROM users
      WHERE id = auth.uid()
      AND role IN ('ADMIN', 'SYSTEM_ADMIN')
    )
  );

-- =====================
-- BANK ACCOUNTS
-- =====================
CREATE TABLE IF NOT EXISTS bank_accounts (
  id uuid PRIMARY KEY DEFAULT uuid_generate_v4(),
  account_number text UNIQUE NOT NULL,
  account_name text NOT NULL,
  bank_name text NOT NULL,
  branch text NOT NULL DEFAULT '',
  is_active boolean DEFAULT true,
  created_at timestamptz DEFAULT now(),
  updated_at timestamptz DEFAULT now()
);

ALTER TABLE bank_accounts ENABLE ROW LEVEL SECURITY;

CREATE POLICY "Finance staff can view bank accounts"
  ON bank_accounts FOR SELECT
  TO authenticated
  USING (
    EXISTS (
      SELECT 1 FROM users
      WHERE id = auth.uid()
      AND role IN ('FINANCE_STAFF', 'ACCOUNTING_HEAD', 'ADMIN', 'SYSTEM_ADMIN')
    )
  );

CREATE POLICY "Admins can manage bank accounts"
  ON bank_accounts FOR ALL
  TO authenticated
  USING (
    EXISTS (
      SELECT 1 FROM users
      WHERE id = auth.uid()
      AND role IN ('ADMIN', 'SYSTEM_ADMIN')
    )
  );

-- =====================
-- DOCUMENTS
-- =====================
CREATE TABLE IF NOT EXISTS documents (
  id uuid PRIMARY KEY DEFAULT uuid_generate_v4(),
  file_name text NOT NULL,
  file_type text NOT NULL,
  file_size integer NOT NULL DEFAULT 0,
  uploaded_by_id uuid NOT NULL REFERENCES users(id),
  uploaded_at timestamptz DEFAULT now(),
  document_type text NOT NULL DEFAULT 'OTHER' CHECK (document_type IN ('PURCHASE_ORDER', 'INVOICE', 'RECEIPT', 'QUOTATION', 'CONTRACT', 'SUPPORTING_DOCUMENT', 'OTHER')),
  url text NOT NULL,
  created_at timestamptz DEFAULT now()
);

ALTER TABLE documents ENABLE ROW LEVEL SECURITY;

CREATE POLICY "Users can view documents they uploaded"
  ON documents FOR SELECT
  TO authenticated
  USING (uploaded_by_id = auth.uid());

CREATE POLICY "Users can upload documents"
  ON documents FOR INSERT
  TO authenticated
  WITH CHECK (uploaded_by_id = auth.uid());

-- =====================
-- REQUISITION SLIPS
-- =====================
CREATE TABLE IF NOT EXISTS requisition_slips (
  id uuid PRIMARY KEY DEFAULT uuid_generate_v4(),
  requisition_number text UNIQUE NOT NULL,
  request_date date NOT NULL DEFAULT CURRENT_DATE,
  requester_id uuid NOT NULL REFERENCES users(id),
  department_id uuid NOT NULL REFERENCES departments(id),
  purpose text NOT NULL DEFAULT '',
  status text NOT NULL DEFAULT 'DRAFT' CHECK (status IN ('DRAFT', 'SUBMITTED', 'PENDING_APPROVAL', 'APPROVED', 'REJECTED', 'CANCELLED', 'COMPLETED')),
  current_approval_level integer DEFAULT 0,
  created_at timestamptz DEFAULT now(),
  updated_at timestamptz DEFAULT now()
);

ALTER TABLE requisition_slips ENABLE ROW LEVEL SECURITY;

CREATE POLICY "Users can view their own requisitions"
  ON requisition_slips FOR SELECT
  TO authenticated
  USING (requester_id = auth.uid());

CREATE POLICY "Users can view requisitions in their department"
  ON requisition_slips FOR SELECT
  TO authenticated
  USING (
    department_id IN (
      SELECT department_id FROM users WHERE id = auth.uid()
    )
  );

CREATE POLICY "Approvers can view pending requisitions"
  ON requisition_slips FOR SELECT
  TO authenticated
  USING (
    EXISTS (
      SELECT 1 FROM approvers
      WHERE user_id = auth.uid()
      AND can_approve_requisitions = true
    )
  );

CREATE POLICY "Users can create requisitions"
  ON requisition_slips FOR INSERT
  TO authenticated
  WITH CHECK (requester_id = auth.uid());

CREATE POLICY "Users can update their own draft requisitions"
  ON requisition_slips FOR UPDATE
  TO authenticated
  USING (requester_id = auth.uid() AND status = 'DRAFT')
  WITH CHECK (requester_id = auth.uid());

CREATE POLICY "Approvers can update requisition status"
  ON requisition_slips FOR UPDATE
  TO authenticated
  USING (
    EXISTS (
      SELECT 1 FROM approvers
      WHERE user_id = auth.uid()
      AND can_approve_requisitions = true
    )
  );

-- =====================
-- REQUEST ITEMS
-- =====================
CREATE TABLE IF NOT EXISTS request_items (
  id uuid PRIMARY KEY DEFAULT uuid_generate_v4(),
  requisition_slip_id uuid NOT NULL REFERENCES requisition_slips(id) ON DELETE CASCADE,
  description text NOT NULL,
  quantity decimal(10,2) NOT NULL DEFAULT 0,
  unit text NOT NULL DEFAULT 'pcs',
  estimated_cost decimal(15,2) DEFAULT 0,
  specification text DEFAULT '',
  created_at timestamptz DEFAULT now()
);

ALTER TABLE request_items ENABLE ROW LEVEL SECURITY;

CREATE POLICY "Users can view items for requisitions they can see"
  ON request_items FOR SELECT
  TO authenticated
  USING (
    EXISTS (
      SELECT 1 FROM requisition_slips
      WHERE id = requisition_slip_id
      AND (
        requester_id = auth.uid()
        OR department_id IN (SELECT department_id FROM users WHERE id = auth.uid())
        OR EXISTS (SELECT 1 FROM approvers WHERE user_id = auth.uid() AND can_approve_requisitions = true)
      )
    )
  );

CREATE POLICY "Users can add items to their draft requisitions"
  ON request_items FOR INSERT
  TO authenticated
  WITH CHECK (
    EXISTS (
      SELECT 1 FROM requisition_slips
      WHERE id = requisition_slip_id
      AND requester_id = auth.uid()
      AND status = 'DRAFT'
    )
  );

CREATE POLICY "Users can update items in their draft requisitions"
  ON request_items FOR UPDATE
  TO authenticated
  USING (
    EXISTS (
      SELECT 1 FROM requisition_slips
      WHERE id = requisition_slip_id
      AND requester_id = auth.uid()
      AND status = 'DRAFT'
    )
  );

CREATE POLICY "Users can delete items from their draft requisitions"
  ON request_items FOR DELETE
  TO authenticated
  USING (
    EXISTS (
      SELECT 1 FROM requisition_slips
      WHERE id = requisition_slip_id
      AND requester_id = auth.uid()
      AND status = 'DRAFT'
    )
  );

-- =====================
-- REQUISITIONS FOR PAYMENT
-- =====================
CREATE TABLE IF NOT EXISTS requisitions_for_payment (
  id uuid PRIMARY KEY DEFAULT uuid_generate_v4(),
  rfp_number text UNIQUE NOT NULL,
  request_date date NOT NULL DEFAULT CURRENT_DATE,
  requester_id uuid NOT NULL REFERENCES users(id),
  department_id uuid NOT NULL REFERENCES departments(id),
  payee_name text NOT NULL,
  payee_details text DEFAULT '',
  amount decimal(15,2) NOT NULL DEFAULT 0 CHECK (amount > 0),
  purpose text NOT NULL DEFAULT '',
  category text NOT NULL DEFAULT 'OTHER' CHECK (category IN ('SUPPLIER_PAYMENT', 'UTILITY_PAYMENT', 'SALARY_ALLOWANCE', 'PETTY_CASH', 'REIMBURSEMENT', 'OTHER')),
  status text NOT NULL DEFAULT 'DRAFT' CHECK (status IN ('DRAFT', 'SUBMITTED', 'PENDING_APPROVAL', 'APPROVED', 'REJECTED', 'CV_GENERATED', 'CHECK_ISSUED', 'DISBURSED', 'CANCELLED')),
  check_number text,
  current_approval_level integer DEFAULT 0,
  created_at timestamptz DEFAULT now(),
  updated_at timestamptz DEFAULT now()
);

ALTER TABLE requisitions_for_payment ENABLE ROW LEVEL SECURITY;

CREATE POLICY "Users can view their own payment requisitions"
  ON requisitions_for_payment FOR SELECT
  TO authenticated
  USING (requester_id = auth.uid());

CREATE POLICY "Users can view payment requisitions in their department"
  ON requisitions_for_payment FOR SELECT
  TO authenticated
  USING (
    department_id IN (
      SELECT department_id FROM users WHERE id = auth.uid()
    )
  );

CREATE POLICY "Finance and approvers can view payment requisitions"
  ON requisitions_for_payment FOR SELECT
  TO authenticated
  USING (
    EXISTS (
      SELECT 1 FROM users
      WHERE id = auth.uid()
      AND (
        role IN ('FINANCE_STAFF', 'ACCOUNTING_HEAD', 'ADMIN', 'SYSTEM_ADMIN')
        OR EXISTS (SELECT 1 FROM approvers WHERE user_id = auth.uid() AND can_approve_payments = true)
      )
    )
  );

CREATE POLICY "Users can create payment requisitions"
  ON requisitions_for_payment FOR INSERT
  TO authenticated
  WITH CHECK (requester_id = auth.uid());

CREATE POLICY "Users can update their own draft payment requisitions"
  ON requisitions_for_payment FOR UPDATE
  TO authenticated
  USING (requester_id = auth.uid() AND status = 'DRAFT')
  WITH CHECK (requester_id = auth.uid());

CREATE POLICY "Approvers and finance can update payment requisitions"
  ON requisitions_for_payment FOR UPDATE
  TO authenticated
  USING (
    EXISTS (
      SELECT 1 FROM users
      WHERE id = auth.uid()
      AND (
        role IN ('FINANCE_STAFF', 'ACCOUNTING_HEAD', 'ADMIN', 'SYSTEM_ADMIN')
        OR EXISTS (SELECT 1 FROM approvers WHERE user_id = auth.uid() AND can_approve_payments = true)
      )
    )
  );

-- =====================
-- RFP DOCUMENTS (Junction Table)
-- =====================
CREATE TABLE IF NOT EXISTS rfp_documents (
  id uuid PRIMARY KEY DEFAULT uuid_generate_v4(),
  rfp_id uuid NOT NULL REFERENCES requisitions_for_payment(id) ON DELETE CASCADE,
  document_id uuid NOT NULL REFERENCES documents(id) ON DELETE CASCADE,
  created_at timestamptz DEFAULT now(),
  UNIQUE(rfp_id, document_id)
);

ALTER TABLE rfp_documents ENABLE ROW LEVEL SECURITY;

CREATE POLICY "Users can view documents for RFPs they can access"
  ON rfp_documents FOR SELECT
  TO authenticated
  USING (
    EXISTS (
      SELECT 1 FROM requisitions_for_payment
      WHERE id = rfp_id
      AND (
        requester_id = auth.uid()
        OR department_id IN (SELECT department_id FROM users WHERE id = auth.uid())
        OR EXISTS (
          SELECT 1 FROM users
          WHERE id = auth.uid()
          AND (
            role IN ('FINANCE_STAFF', 'ACCOUNTING_HEAD', 'ADMIN', 'SYSTEM_ADMIN')
            OR EXISTS (SELECT 1 FROM approvers WHERE user_id = auth.uid() AND can_approve_payments = true)
          )
        )
      )
    )
  );

CREATE POLICY "Users can attach documents to their RFPs"
  ON rfp_documents FOR INSERT
  TO authenticated
  WITH CHECK (
    EXISTS (
      SELECT 1 FROM requisitions_for_payment
      WHERE id = rfp_id
      AND requester_id = auth.uid()
    )
  );

-- =====================
-- CHECK VOUCHERS
-- =====================
CREATE TABLE IF NOT EXISTS check_vouchers (
  id uuid PRIMARY KEY DEFAULT uuid_generate_v4(),
  cv_number text UNIQUE NOT NULL,
  rfp_id uuid NOT NULL REFERENCES requisitions_for_payment(id),
  amount decimal(15,2) NOT NULL DEFAULT 0,
  prepared_by_id uuid NOT NULL REFERENCES users(id),
  checked_by_id uuid REFERENCES users(id),
  approved_by_id uuid REFERENCES users(id),
  status text NOT NULL DEFAULT 'GENERATED' CHECK (status IN ('GENERATED', 'VERIFIED', 'APPROVED', 'CANCELLED')),
  issue_date date DEFAULT CURRENT_DATE,
  created_at timestamptz DEFAULT now(),
  updated_at timestamptz DEFAULT now()
);

ALTER TABLE check_vouchers ENABLE ROW LEVEL SECURITY;

CREATE POLICY "Finance staff can view check vouchers"
  ON check_vouchers FOR SELECT
  TO authenticated
  USING (
    EXISTS (
      SELECT 1 FROM users
      WHERE id = auth.uid()
      AND role IN ('FINANCE_STAFF', 'ACCOUNTING_HEAD', 'ADMIN', 'SYSTEM_ADMIN')
    )
  );

CREATE POLICY "Finance staff can create check vouchers"
  ON check_vouchers FOR INSERT
  TO authenticated
  WITH CHECK (
    EXISTS (
      SELECT 1 FROM users
      WHERE id = auth.uid()
      AND role IN ('FINANCE_STAFF', 'ACCOUNTING_HEAD', 'ADMIN', 'SYSTEM_ADMIN')
    )
  );

CREATE POLICY "Finance staff can update check vouchers"
  ON check_vouchers FOR UPDATE
  TO authenticated
  USING (
    EXISTS (
      SELECT 1 FROM users
      WHERE id = auth.uid()
      AND role IN ('FINANCE_STAFF', 'ACCOUNTING_HEAD', 'ADMIN', 'SYSTEM_ADMIN')
    )
  );

-- =====================
-- CHECKS
-- =====================
CREATE TABLE IF NOT EXISTS checks (
  id uuid PRIMARY KEY DEFAULT uuid_generate_v4(),
  check_number text UNIQUE NOT NULL,
  check_voucher_id uuid NOT NULL REFERENCES check_vouchers(id),
  payee text NOT NULL,
  amount decimal(15,2) NOT NULL DEFAULT 0,
  issue_date date NOT NULL DEFAULT CURRENT_DATE,
  bank_account_id uuid NOT NULL REFERENCES bank_accounts(id),
  status text NOT NULL DEFAULT 'ISSUED' CHECK (status IN ('ISSUED', 'DISBURSED', 'CLEARED', 'CANCELLED', 'VOIDED')),
  cleared_date date,
  disbursed_by_id uuid REFERENCES users(id),
  received_by text,
  received_date date,
  created_at timestamptz DEFAULT now(),
  updated_at timestamptz DEFAULT now()
);

ALTER TABLE checks ENABLE ROW LEVEL SECURITY;

CREATE POLICY "Finance staff can view checks"
  ON checks FOR SELECT
  TO authenticated
  USING (
    EXISTS (
      SELECT 1 FROM users
      WHERE id = auth.uid()
      AND role IN ('FINANCE_STAFF', 'ACCOUNTING_HEAD', 'ADMIN', 'SYSTEM_ADMIN')
    )
  );

CREATE POLICY "Finance staff can create checks"
  ON checks FOR INSERT
  TO authenticated
  WITH CHECK (
    EXISTS (
      SELECT 1 FROM users
      WHERE id = auth.uid()
      AND role IN ('FINANCE_STAFF', 'ACCOUNTING_HEAD', 'ADMIN', 'SYSTEM_ADMIN')
    )
  );

CREATE POLICY "Finance staff can update checks"
  ON checks FOR UPDATE
  TO authenticated
  USING (
    EXISTS (
      SELECT 1 FROM users
      WHERE id = auth.uid()
      AND role IN ('FINANCE_STAFF', 'ACCOUNTING_HEAD', 'ADMIN', 'SYSTEM_ADMIN')
    )
  );

-- =====================
-- OTHER REQUESTS
-- =====================
CREATE TABLE IF NOT EXISTS other_requests (
  id uuid PRIMARY KEY DEFAULT uuid_generate_v4(),
  request_number text UNIQUE NOT NULL,
  request_type text NOT NULL DEFAULT 'OTHER' CHECK (request_type IN ('PURCHASE_REQUEST', 'SERVICE_REQUEST', 'FACILITY_REQUEST', 'IT_REQUEST', 'HR_REQUEST', 'OTHER')),
  request_date date NOT NULL DEFAULT CURRENT_DATE,
  requester_id uuid NOT NULL REFERENCES users(id),
  department_id uuid NOT NULL REFERENCES departments(id),
  description text NOT NULL,
  details text DEFAULT '',
  status text NOT NULL DEFAULT 'DRAFT' CHECK (status IN ('DRAFT', 'SUBMITTED', 'PENDING_APPROVAL', 'APPROVED', 'REJECTED', 'IN_PROGRESS', 'COMPLETED', 'CANCELLED')),
  current_approval_level integer DEFAULT 0,
  created_at timestamptz DEFAULT now(),
  updated_at timestamptz DEFAULT now()
);

ALTER TABLE other_requests ENABLE ROW LEVEL SECURITY;

CREATE POLICY "Users can view their own requests"
  ON other_requests FOR SELECT
  TO authenticated
  USING (requester_id = auth.uid());

CREATE POLICY "Users can view requests in their department"
  ON other_requests FOR SELECT
  TO authenticated
  USING (
    department_id IN (
      SELECT department_id FROM users WHERE id = auth.uid()
    )
  );

CREATE POLICY "Approvers can view pending requests"
  ON other_requests FOR SELECT
  TO authenticated
  USING (
    EXISTS (
      SELECT 1 FROM approvers WHERE user_id = auth.uid()
    )
  );

CREATE POLICY "Users can create requests"
  ON other_requests FOR INSERT
  TO authenticated
  WITH CHECK (requester_id = auth.uid());

CREATE POLICY "Users can update their own draft requests"
  ON other_requests FOR UPDATE
  TO authenticated
  USING (requester_id = auth.uid() AND status = 'DRAFT')
  WITH CHECK (requester_id = auth.uid());

CREATE POLICY "Approvers can update request status"
  ON other_requests FOR UPDATE
  TO authenticated
  USING (
    EXISTS (
      SELECT 1 FROM approvers WHERE user_id = auth.uid()
    )
  );

-- =====================
-- APPROVAL RECORDS
-- =====================
CREATE TABLE IF NOT EXISTS approval_records (
  id uuid PRIMARY KEY DEFAULT uuid_generate_v4(),
  approver_id uuid NOT NULL REFERENCES users(id),
  action text NOT NULL CHECK (action IN ('SUBMITTED', 'APPROVED', 'REJECTED', 'RETURNED', 'CANCELLED')),
  comments text DEFAULT '',
  level integer NOT NULL DEFAULT 1,
  entity_type text NOT NULL CHECK (entity_type IN ('REQUISITION_SLIP', 'REQUISITION_FOR_PAYMENT', 'OTHER_REQUEST')),
  entity_id uuid NOT NULL,
  timestamp timestamptz DEFAULT now()
);

ALTER TABLE approval_records ENABLE ROW LEVEL SECURITY;

CREATE POLICY "Users can view approval records for their requests"
  ON approval_records FOR SELECT
  TO authenticated
  USING (
    (entity_type = 'REQUISITION_SLIP' AND EXISTS (
      SELECT 1 FROM requisition_slips WHERE id = entity_id AND requester_id = auth.uid()
    ))
    OR (entity_type = 'REQUISITION_FOR_PAYMENT' AND EXISTS (
      SELECT 1 FROM requisitions_for_payment WHERE id = entity_id AND requester_id = auth.uid()
    ))
    OR (entity_type = 'OTHER_REQUEST' AND EXISTS (
      SELECT 1 FROM other_requests WHERE id = entity_id AND requester_id = auth.uid()
    ))
    OR EXISTS (
      SELECT 1 FROM users WHERE id = auth.uid() AND role IN ('ADMIN', 'SYSTEM_ADMIN')
    )
  );

CREATE POLICY "Approvers can view approval records"
  ON approval_records FOR SELECT
  TO authenticated
  USING (
    EXISTS (
      SELECT 1 FROM approvers WHERE user_id = auth.uid()
    )
  );

CREATE POLICY "Approvers can create approval records"
  ON approval_records FOR INSERT
  TO authenticated
  WITH CHECK (
    approver_id = auth.uid()
    AND EXISTS (
      SELECT 1 FROM approvers WHERE user_id = auth.uid()
    )
  );

-- =====================
-- INDEXES
-- =====================
CREATE INDEX IF NOT EXISTS idx_users_department ON users(department_id);
CREATE INDEX IF NOT EXISTS idx_users_role ON users(role);
CREATE INDEX IF NOT EXISTS idx_requisition_slips_requester ON requisition_slips(requester_id);
CREATE INDEX IF NOT EXISTS idx_requisition_slips_department ON requisition_slips(department_id);
CREATE INDEX IF NOT EXISTS idx_requisition_slips_status ON requisition_slips(status);
CREATE INDEX IF NOT EXISTS idx_rfp_requester ON requisitions_for_payment(requester_id);
CREATE INDEX IF NOT EXISTS idx_rfp_department ON requisitions_for_payment(department_id);
CREATE INDEX IF NOT EXISTS idx_rfp_status ON requisitions_for_payment(status);
CREATE INDEX IF NOT EXISTS idx_other_requests_requester ON other_requests(requester_id);
CREATE INDEX IF NOT EXISTS idx_other_requests_status ON other_requests(status);
CREATE INDEX IF NOT EXISTS idx_approval_records_entity ON approval_records(entity_type, entity_id);

-- =====================
-- FUNCTIONS
-- =====================

-- Function to update updated_at timestamp
CREATE OR REPLACE FUNCTION update_updated_at_column()
RETURNS TRIGGER AS $$
BEGIN
  NEW.updated_at = now();
  RETURN NEW;
END;
$$ LANGUAGE plpgsql;

-- Triggers for updated_at
DROP TRIGGER IF EXISTS update_departments_updated_at ON departments;
CREATE TRIGGER update_departments_updated_at BEFORE UPDATE ON departments
  FOR EACH ROW EXECUTE FUNCTION update_updated_at_column();

DROP TRIGGER IF EXISTS update_users_updated_at ON users;
CREATE TRIGGER update_users_updated_at BEFORE UPDATE ON users
  FOR EACH ROW EXECUTE FUNCTION update_updated_at_column();

DROP TRIGGER IF EXISTS update_requisition_slips_updated_at ON requisition_slips;
CREATE TRIGGER update_requisition_slips_updated_at BEFORE UPDATE ON requisition_slips
  FOR EACH ROW EXECUTE FUNCTION update_updated_at_column();

DROP TRIGGER IF EXISTS update_rfp_updated_at ON requisitions_for_payment;
CREATE TRIGGER update_rfp_updated_at BEFORE UPDATE ON requisitions_for_payment
  FOR EACH ROW EXECUTE FUNCTION update_updated_at_column();

DROP TRIGGER IF EXISTS update_check_vouchers_updated_at ON check_vouchers;
CREATE TRIGGER update_check_vouchers_updated_at BEFORE UPDATE ON check_vouchers
  FOR EACH ROW EXECUTE FUNCTION update_updated_at_column();

DROP TRIGGER IF EXISTS update_checks_updated_at ON checks;
CREATE TRIGGER update_checks_updated_at BEFORE UPDATE ON checks
  FOR EACH ROW EXECUTE FUNCTION update_updated_at_column();

DROP TRIGGER IF EXISTS update_other_requests_updated_at ON other_requests;
CREATE TRIGGER update_other_requests_updated_at BEFORE UPDATE ON other_requests
  FOR EACH ROW EXECUTE FUNCTION update_updated_at_column();