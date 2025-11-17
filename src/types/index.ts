export type RequisitionStatus =
  | 'DRAFT'
  | 'SUBMITTED'
  | 'PENDING_APPROVAL'
  | 'APPROVED'
  | 'REJECTED'
  | 'CANCELLED'
  | 'COMPLETED';

export type PaymentStatus =
  | 'DRAFT'
  | 'SUBMITTED'
  | 'PENDING_APPROVAL'
  | 'APPROVED'
  | 'REJECTED'
  | 'CV_GENERATED'
  | 'CHECK_ISSUED'
  | 'DISBURSED'
  | 'CANCELLED';

export type CVStatus = 'GENERATED' | 'VERIFIED' | 'APPROVED' | 'CANCELLED';

export type CheckStatus = 'ISSUED' | 'DISBURSED' | 'CLEARED' | 'CANCELLED' | 'VOIDED';

export type AdjustmentStatus = 'PENDING' | 'APPROVED' | 'REJECTED';

export type MaterialIssuanceStatus = 'PENDING' | 'APPROVED' | 'REJECTED' | 'ISSUED';

export type PersonnelRequestStatus = 
  | 'DRAFT'
  | 'SUBMITTED'
  | 'HR_REVIEW'
  | 'PENDING_APPROVAL'
  | 'APPROVED'
  | 'REJECTED'
  | 'RECRUITING'
  | 'FILLED'
  | 'CANCELLED';

export type EmploymentType = 
  | 'REGULAR'
  | 'CONTRACTUAL'
  | 'PART_TIME'
  | 'PROJECT_BASED'
  | 'TEMPORARY'
  | 'PROBATIONARY';

export type SalaryRange = 
  | 'ENTRY_LEVEL'
  | 'JUNIOR'
  | 'MID_LEVEL'
  | 'SENIOR'
  | 'MANAGERIAL'
  | 'EXECUTIVE';

export type UrgencyLevel = 'LOW' | 'MEDIUM' | 'HIGH' | 'IMMEDIATE';

export type TripType = 'ONE_WAY' | 'ROUND_TRIP';

export type PlaneTicketStatus = 
  | 'DRAFT'
  | 'SUBMITTED'
  | 'APPROVED'
  | 'REJECTED'
  | 'BOOKED'
  | 'CANCELLED';

export type CashAdvanceStatus = 
  | 'DRAFT'
  | 'SUBMITTED'
  | 'APPROVED'
  | 'REJECTED'
  | 'DISBURSED'
  | 'REPAYING'
  | 'COMPLETED'
  | 'CANCELLED';

export type ApprovalAction = 'SUBMITTED' | 'APPROVED' | 'REJECTED' | 'RETURNED' | 'CANCELLED';

export type UserRole =
  | 'REQUESTER'
  | 'APPROVER'
  | 'FINANCE_STAFF'
  | 'ACCOUNTING_HEAD'
  | 'DEPARTMENT_HEAD'
  | 'ADMIN'
  | 'SYSTEM_ADMIN'
  | 0 | 1 | 2 | 3 | 4 | 5 | 6; // Backend enum values

export type PaymentCategory =
  | 'SUPPLIER_PAYMENT'
  | 'UTILITY_PAYMENT'
  | 'SALARY_ALLOWANCE'
  | 'PETTY_CASH'
  | 'REIMBURSEMENT'
  | 'OTHER';

export type DepartmentType =
  | 'WS'
  | 'ENGINEERING'
  | 'OPERATIONS'
  | 'HR_ADMIN_FINANCE'
  | 'MATERIALS'
  | 'SALES';

export type DocumentType =
  | 'PURCHASE_ORDER'
  | 'INVOICE'
  | 'RECEIPT'
  | 'QUOTATION'
  | 'CONTRACT'
  | 'SUPPORTING_DOCUMENT'
  | 'OTHER';

export type RequestType =
  | 'PURCHASE_REQUEST'
  | 'SERVICE_REQUEST'
  | 'FACILITY_REQUEST'
  | 'IT_REQUEST'
  | 'HR_REQUEST'
  | 'OTHER';

export type RequestStatus =
  | 'DRAFT'
  | 'SUBMITTED'
  | 'PENDING_APPROVAL'
  | 'APPROVED'
  | 'REJECTED'
  | 'IN_PROGRESS'
  | 'COMPLETED'
  | 'CANCELLED';

export type EntityType = 'REQUISITION_SLIP' | 'REQUISITION_FOR_PAYMENT' | 'OTHER_REQUEST';

export interface Department {
  id: string;
  department_code: string;
  department_name: string;
  department_type: DepartmentType;
  head_of_department_id: string | null;
  cost_center: string;
  budget_limit: number;
  created_at: string;
  updated_at: string;
}

export interface User {
  id: string;
  employeeId: string;
  firstName: string;
  lastName: string;
  email: string;
  departmentId: string | null;
  position: string;
  role: UserRole | number; // Can be string or number from backend enum
  isActive: boolean;
  createdAt: string;
  updatedAt: string;
  departmentName?: string;
  department?: Department;
}

export interface Approver {
  id: string;
  user_id: string;
  level: number;
  approval_limit: number;
  can_approve_requisitions: boolean;
  can_approve_payments: boolean;
  delegate_to_id: string | null;
  created_at: string;
  updated_at: string;
  user?: User;
}

export interface BankAccount {
  id: string;
  account_number: string;
  account_name: string;
  bank_name: string;
  branch: string;
  is_active: boolean;
  created_at: string;
  updated_at: string;
}

export interface Document {
  id: string;
  file_name: string;
  file_type: string;
  file_size: number;
  uploaded_by_id: string;
  uploaded_at: string;
  document_type: DocumentType;
  url: string;
  created_at: string;
  uploaded_by?: User;
}

export interface RequestItem {
  id: string;
  requisition_slip_id: string;
  description: string;
  quantity: number;
  unit: string;
  estimated_cost: number;
  specification: string;
  created_at: string;
}

export interface RequisitionSlip {
  id: string;
  requisition_number: string;
  request_date: string;
  requester_id: string;
  department_id: string;
  purpose: string;
  status: RequisitionStatus;
  current_approval_level: number;
  created_at: string;
  updated_at: string;
  requester?: User;
  department?: Department;
  items?: RequestItem[];
  approval_history?: ApprovalRecord[];
}

export interface RequisitionForPayment {
  id: string;
  rfp_number: string;
  series_code: string; // S, U, or G
  request_date: string;
  date_needed: string;
  requester_id: string;
  department_id: string;
  requesting_department: DepartmentType;
  payee_name: string;
  payee_details: string;
  amount: number;
  purpose: string;
  particulars: string; // Purpose of payment from form
  category: PaymentCategory;
  status: PaymentStatus;
  check_number: string | null;
  current_approval_level: number;
  
  // Requisition tracking
  requisitioned_by_id: string | null;
  requisitioned_date: string | null;
  
  // Business Manager approval
  business_manager_approved_id: string | null;
  business_manager_approved_date: string | null;
  
  // Processing dates
  accounting_date_clerk_issued: string | null;
  treasury_date_released: string | null;
  
  // Version tracking
  revision_number: number;
  revision_effectivity_date: string | null;
  
  created_at: string;
  updated_at: string;
  requester?: User;
  requisitioned_by?: User;
  business_manager_approved?: User;
  department?: Department;
  documents?: Document[];
  approval_history?: ApprovalRecord[];
  check_voucher?: CheckVoucher;
}

export interface CheckVoucher {
  id: string;
  cv_number: string;
  rfp_id: string;
  amount: number;
  prepared_by_id: string;
  checked_by_id: string | null;
  approved_by_id: string | null;
  status: CVStatus;
  issue_date: string;
  created_at: string;
  updated_at: string;
  rfp?: RequisitionForPayment;
  prepared_by?: User;
  checked_by?: User;
  approved_by?: User;
}

export interface Check {
  id: string;
  check_number: string;
  check_voucher_id: string;
  payee: string;
  amount: number;
  issue_date: string;
  bank_account_id: string;
  status: CheckStatus;
  cleared_date: string | null;
  disbursed_by_id: string | null;
  received_by: string | null;
  received_date: string | null;
  created_at: string;
  updated_at: string;
  check_voucher?: CheckVoucher;
  bank_account?: BankAccount;
  disbursed_by?: User;
}

export interface OtherRequest {
  id: string;
  request_number: string;
  request_type: RequestType;
  request_date: string;
  requester_id: string;
  department_id: string;
  description: string;
  details: string;
  status: RequestStatus;
  current_approval_level: number;
  created_at: string;
  updated_at: string;
  requester?: User;
  department?: Department;
  approval_history?: ApprovalRecord[];
}

export interface AdjustmentRequest {
  id: string;
  rfa_number: string;
  request_date: string;
  requested_by_id: string;
  department_id: string;
  purpose: string;
  details: string;
  amount_adjusted: number;
  business_manager_id: string | null;
  status: AdjustmentStatus;
  approved_by_id: string | null;
  approved_date: string | null;
  created_at: string;
  updated_at: string;
  requested_by?: User;
  business_manager?: User;
  approved_by?: User;
  department?: Department;
}

export interface MaterialItem {
  id: string;
  material_issuance_slip_id: string;
  description: string;
  uom: string;
  required_quantity: number;
  issued_quantity: number;
  remarks: string | null;
  created_at: string;
  updated_at: string;
}

export interface MaterialIssuanceSlip {
  id: string;
  mis_number: string;
  charged_to: string;
  project_number: string;
  date: string;
  issued_by_id: string;
  approved_by_id: string | null;
  received_by_id: string | null;
  department_id: string;
  status: MaterialIssuanceStatus;
  approved_date: string | null;
  issued_date: string | null;
  remarks: string | null;
  created_at: string;
  updated_at: string;
  issued_by?: User;
  approved_by?: User;
  received_by?: User;
  department?: Department;
  items?: MaterialItem[];
}

export interface PersonnelRequest {
  id: string;
  request_number: string;
  request_date: string;
  requested_by_id: string;
  department_id: string;
  
  // Position Details
  position_title: string;
  number_of_positions: number;
  employment_type: EmploymentType;
  salary_range: SalaryRange | null;
  
  // Job Requirements
  educational_requirement: string;
  experience_required: string;
  skills_required: string[];
  
  // Job Description
  job_purpose: string;
  key_responsibilities: string[];
  reporting_to: string | null;
  
  // Justification
  reason_for_request: string;
  urgency: UrgencyLevel;
  expected_start_date: string | null;
  
  // Budget
  budget_approved: boolean;
  budget_code: string | null;
  annual_cost: number | null;
  
  // Approvals
  reviewed_by_id: string | null;
  reviewed_date: string | null;
  approved_by_id: string | null;
  approved_date: string | null;
  rejection_reason: string | null;
  
  status: PersonnelRequestStatus;
  current_approval_level: number;
  created_at: string;
  updated_at: string;
  
  // Navigation
  requested_by?: User;
  department?: Department;
  reviewed_by?: User;
  approved_by?: User;
}

export interface PlaneTicketRequest {
  id: string;
  first_name: string;
  middle_name: string | null;
  family_name: string;
  contact_number: string;
  charge_to: string;
  trip_type: TripType;
  departure_date: string;
  departure_location: string;
  return_date: string | null;
  return_location: string | null;
  baggage: string | null;
  purpose_of_travel: string;
  request_number: string;
  status: PlaneTicketStatus;
  prepared_by_id: string;
  approved_by_id: string | null;
  approved_date: string | null;
  rejection_reason: string | null;
  booking_reference: string | null;
  booking_date: string | null;
  airline: string | null;
  flight_number: string | null;
  ticket_cost: number | null;
  notes: string | null;
  created_at: string;
  updated_at: string | null;
  
  // Navigation
  prepared_by?: User;
  approved_by?: User;
}

export interface CashAdvanceAgreement {
  id: string;
  employee_id: string;
  employee_name: string;
  agreement_number: string;
  cash_advance_amount: number;
  repayment_amount: number;
  repayment_terms: string | null;
  signed_date: string;
  status: CashAdvanceStatus;
  approved_by_id: string | null;
  approved_date: string | null;
  rejection_reason: string | null;
  disbursement_date: string | null;
  disbursement_method: string | null;
  disbursement_reference: string | null;
  amount_repaid: number | null;
  remaining_balance: number | null;
  completion_date: string | null;
  purpose: string | null;
  notes: string | null;
  created_at: string;
  updated_at: string | null;
  
  // Navigation
  employee?: User;
  approved_by?: User;
}

export interface ApprovalRecord {
  id: string;
  approver_id: string;
  action: ApprovalAction;
  comments: string;
  level: number;
  entity_type: EntityType;
  entity_id: string;
  timestamp: string;
  approver?: User;
}
