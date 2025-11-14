# Document Flow System - Gap Analysis
**Model Version**: v2 (November 14, 2025)  
**Analysis Date**: November 14, 2025  
**Current Implementation**: Backend API + React Frontend (Partial)

## Executive Summary

This document identifies gaps between the UEMF model v2 (`document-flow-model-v2.ueml`) and the current implementation. The system has been migrated from Supabase to ASP.NET Core Web API with partial implementation of core payment workflows.

### Implementation Status Overview
- ✅ **COMPLETED**: 30% - Basic requisition and payment workflows
- 🟡 **PARTIAL**: 25% - Missing form fields and validations
- ❌ **NOT STARTED**: 45% - New document types, adjustments, travel, materials, personnel

---

## 1. ENTITY GAPS

### ✅ Fully Implemented Entities
- **User**: ✅ Complete with all core fields
- **Department**: ✅ Implemented with basic fields
- **RequisitionSlip**: ✅ Core fields implemented
- **RequestItem**: ✅ Implemented as line items
- **CheckVoucher**: ✅ Basic implementation exists
- **Check**: ✅ Basic implementation exists
- **BankAccount**: ✅ Implemented
- **Approver**: ✅ Implemented with approval limits
- **ApprovalRecord**: ✅ Implemented for audit trail

### 🟡 Partially Implemented Entities

#### RequisitionForPayment (60% Complete)
**Implemented:**
- ✅ id, rfpNumber, dateRequested, payee, amount
- ✅ requestingDepartment (as department_id reference)
- ✅ status, createdAt, updatedAt
- ✅ Basic approval workflow

**Missing from v2 Model:**
- ❌ `seriesCode` (S, U, G codes from form) - **CRITICAL**
- ❌ `dateNeeded` - when payment is needed
- ❌ `particulars` (Purpose of payment) - using generic `purpose` field
- ❌ `requisitionedBy` + `requisitionedDate` (separate from requester)
- ❌ `businessManagerApproved` + `businessManagerApprovedDate`
- ❌ `accountingDateClerkIssued` - date accounting processed
- ❌ `treasuryDateReleased` - date treasury released payment
- ❌ `revisionNumber` + `revisionEffectivityDate` - version tracking
- ❌ `attachments` - list of supporting documents

**Migration Required:**
```sql
ALTER TABLE requisitions_for_payment 
  ADD COLUMN series_code VARCHAR(1) CHECK (series_code IN ('S', 'U', 'G')),
  ADD COLUMN date_needed DATE,
  ADD COLUMN particulars TEXT,
  ADD COLUMN requisitioned_by_id UUID REFERENCES users(id),
  ADD COLUMN requisitioned_date DATE,
  ADD COLUMN business_manager_approved_id UUID REFERENCES users(id),
  ADD COLUMN business_manager_approved_date DATE,
  ADD COLUMN accounting_date_clerk_issued DATE,
  ADD COLUMN treasury_date_released DATE,
  ADD COLUMN revision_number INT DEFAULT 0,
  ADD COLUMN revision_effectivity_date DATE;
```

#### Department (70% Complete)
**Missing:**
- ❌ `departmentType` enum (WS, ENGINEERING, OPERATIONS, HR_ADMIN_FINANCE, MATERIALS, SALES)
- ❌ `headOfDepartment` user reference (has `head_of_department_id` but not enforced)

### ❌ Missing Entities (NOT IMPLEMENTED)

#### 1. RequestForAdjustment + AdjustmentItem
**Purpose**: Adjust RFP amounts after approval  
**Priority**: HIGH  
**Impact**: Cannot handle budget adjustments or corrections

**Required Fields:**
```typescript
entity RequestForAdjustment {
  id: string
  requestNumber: string
  requestDate: date
  requestedBy: User
  approvedBy: User  // Business Manager
  rfpNumber: string  // RFP reference
  adjustments: list<AdjustmentItem>
  status: AdjustmentStatus
}

entity AdjustmentItem {
  id: string
  purposeOfAdjustment: string
  detailsOfAdjustment: string
  amountAdjusted: decimal
}
```

**Enum Needed:**
```typescript
enum AdjustmentStatus {
  DRAFT, SUBMITTED, PENDING_APPROVAL, APPROVED, 
  REJECTED, APPLIED, CANCELLED
}
```

#### 2. PlaneTicketRequest
**Purpose**: Employee travel booking system  
**Priority**: MEDIUM  
**Impact**: No travel management capability

**Required Fields (26 fields):**
```typescript
entity PlaneTicketRequest {
  // Passenger Info
  firstName, middleName?, familyName, birthday?, 
  emailAddress?, contactNumber?, chargeTo?
  
  // Trip Details
  tripType: TripType  // One-way, Round Trip, Multi-City
  
  // Departure
  departureFrom, departureTo, departureDate, 
  departurePreferredTime?, departureBaggage?
  
  // Return (Round Trip)
  returnFrom?, returnTo?, returnDate?, 
  returnPreferredTime?, returnBaggage?
  
  purposeOfTravel: string
  
  // Approvals
  preparedBy, preparedDate, notedBy?, notedDate?,
  approvedBy?, approvedDate?
  
  // Admin Processing
  receivedByAdminStaff?, receivedByAdminDate?, 
  receivedByAdminTime?, creditCardUsed?
  
  status: TicketRequestStatus
  revisionNumber, revisionEffectivityDate
}
```

**Enums Needed:**
```typescript
enum TripType { ONE_WAY, ROUND_TRIP, MULTI_CITY }
enum TicketRequestStatus {
  DRAFT, SUBMITTED, PENDING_DEPT_MANAGER,
  PENDING_APPROVAL, APPROVED, REJECTED,
  BOOKED, TICKETED, COMPLETED, CANCELLED
}
```

#### 3. MaterialIssuanceSlip + MaterialItem
**Purpose**: Warehouse material tracking  
**Priority**: HIGH  
**Impact**: No inventory/materials management

**Required Fields:**
```typescript
entity MaterialIssuanceSlip {
  id, slipNumber
  warehouseLocation: WarehouseType
  chargedTo: string
  projectNumber?, projectPurpose?
  issueDate: date
  items: list<MaterialItem>
  
  // Approvals
  requestedBy, approvedBy?, receivedBy?, receivedDate?
  issuedBy?, issuedDate?
  
  status: MaterialIssuanceStatus
  revisionNumber, revisionEffectivityDate
}

entity MaterialItem {
  id
  itemDescription: string
  uom: string  // Unit of Measure
  requestedQuantity: number
  issuedQuantity: number
  remarks?, serialNumbers?
}
```

**Enums Needed:**
```typescript
enum WarehouseType {
  MAIN_WAREHOUSE, SITE_WAREHOUSE, SATELLITE_WAREHOUSE
}
enum MaterialIssuanceStatus {
  DRAFT, REQUESTED, APPROVED, ISSUED, 
  RECEIVED, COMPLETED, CANCELLED
}
```

#### 4. PersonnelRequest
**Purpose**: Hiring/staffing request management  
**Priority**: MEDIUM  
**Impact**: No HR recruitment workflow

**Required Fields (20+ fields):**
```typescript
entity PersonnelRequest {
  id, requestNumber, requestDate
  requestedBy: User
  department: Department
  
  // Position Details
  positionTitle, numberOfPositions
  employmentType: EmploymentType
  salaryRange?: SalaryRange
  
  // Job Requirements
  educationalRequirement, experienceRequired
  skillsRequired: list<string>
  
  // Job Description
  jobPurpose, keyResponsibilities: list<string>
  reportingTo?
  
  // Justification
  reasonForRequest, urgency: UrgencyLevel
  expectedStartDate?
  
  // Budget
  budgetApproved: boolean
  budgetCode?, annualCost?
  
  // Approvals
  reviewedBy?, reviewedDate?
  approvedBy?, approvedDate?
  
  status: PersonnelRequestStatus
}
```

**Enums Needed:**
```typescript
enum EmploymentType {
  REGULAR, CONTRACTUAL, PART_TIME, 
  PROJECT_BASED, TEMPORARY, PROBATIONARY
}
enum SalaryRange {
  ENTRY_LEVEL, JUNIOR, MID_LEVEL, 
  SENIOR, MANAGERIAL, EXECUTIVE
}
enum UrgencyLevel { IMMEDIATE, HIGH, MEDIUM, LOW }
enum PersonnelRequestStatus {
  DRAFT, SUBMITTED, HR_REVIEW, PENDING_APPROVAL,
  APPROVED, REJECTED, RECRUITING, FILLED, CANCELLED
}
```

#### 5. OtherRequest
**Purpose**: Generic request handler for miscellaneous requests  
**Priority**: LOW  
**Impact**: Limited - catch-all for non-standard requests

**Status**: Partially implemented in model but no backend/frontend

#### 6. Document (Attachments)
**Purpose**: File attachment management  
**Priority**: HIGH  
**Impact**: Cannot attach supporting documents to RFPs

**Required Fields:**
```typescript
entity Document {
  id, fileName, fileType, fileSize
  uploadedBy: User
  uploadedAt: timestamp
  documentType: DocumentType
  url: string
}

enum DocumentType {
  PURCHASE_ORDER, INVOICE, RECEIPT, QUOTATION,
  CONTRACT, SUPPORTING_DOCUMENT, OTHER
}
```

---

## 2. PROCESS GAPS

### ✅ Implemented Processes
- **RequisitionSlipProcess**: ✅ 90% complete
  - Missing: Better rejection handling, return for revision
- **RequisitionForPaymentProcess**: ✅ 70% complete
  - Missing: Treasury release step, accounting clerk tracking

### ❌ Missing Processes

#### 1. RequestForAdjustmentProcess
**States:** CreateAdjustment → ValidateAdjustment → PendingBusinessManagerApproval → ApplyAdjustment → AdjustmentCompleted

**Impact**: Cannot adjust payment amounts after RFP approval

#### 2. PlaneTicketRequestProcess
**States:** CreateTicketRequest → DraftTicket → ValidateTicketRequest → PendingDeptManagerReview → PendingApproval → AdminProcessing → Booked → Ticketed

**Impact**: No travel request workflow

#### 3. MaterialIssuanceProcess
**States:** CreateIssuanceRequest → ValidateIssuance → PendingApproval → PrepareIssuance → IssueToRequester → AwaitReceipt → CompletedIssuance

**Impact**: No warehouse/materials tracking

#### 4. PersonnelRequestProcess
**States:** CreatePersonnelRequest → DraftPersonnel → ValidatePersonnelRequest → HRReview → PendingManagementApproval → RecruitmentPhase → PositionFilled

**Impact**: No HR hiring workflow

#### 5. OtherRequestProcess
**States:** CreateRequest → DraftRequest → ValidateRequest → PendingRequestApproval → CheckNextRequestApprover → ApprovedRequest → InProgress → CompletedRequest

**Status**: Generic request handler - LOW priority

---

## 3. WORKFLOW GAPS

### ✅ Implemented Workflows
- **StandardRequisitionWorkflow**: ✅ Partially implemented
- **PaymentRequestWorkflow**: ✅ Partially implemented

### ❌ Missing Workflows

#### 1. PlaneTicketRequestWorkflow
**Steps:**
1. TicketRequestSubmission (Employee)
2. DepartmentManagerReview (Dept Manager notes request)
3. ManagementApproval (Final approval)
4. AdminStaffBooking (Admin processes and records credit card)

#### 2. MaterialIssuanceWorkflow
**Steps:**
1. IssuanceSlipCreation (Requester)
2. ApprovalProcess (Approver)
3. MaterialPreparation (Warehouse Staff)
4. MaterialReceipt (Requester acknowledges)

#### 3. PersonnelRequestWorkflow
**Steps:**
1. PersonnelRequestSubmission (Dept Head)
2. HRReview (HR Manager provides feedback)
3. ManagementApproval (Management approves budget)
4. RecruitmentInitiation (HR begins recruitment)

---

## 4. BUSINESS RULES GAPS

### ✅ Implemented Rules
- ✅ ApprovalHierarchyRule - amount-based routing
- ✅ DepartmentHeadApproval - department-level approval

### 🟡 Partially Implemented
- 🟡 BusinessManagerApprovalRequired - exists but not enforced in all RFP flows
- 🟡 FinanceVerification - basic implementation, missing accounting clerk tracking

### ❌ Missing Rules

#### 1. SeriesCodeValidation
**Rule**: RFP must have valid series code (S, U, or G)  
**Status**: ❌ Field doesn't exist in database

#### 2. TicketApprovalByDeptManager
**Rule**: Department Manager must note ticket requests  
**Status**: ❌ Entire entity missing

#### 3. MaterialIssuanceApproval
**Rule**: Material issuance requires approval before release  
**Status**: ❌ Entire entity missing

#### 4. PersonnelRequestHRReview
**Rule**: All personnel requests must be reviewed by HR  
**Status**: ❌ Entire entity missing

#### 5. BudgetLimitCheck
**Rule**: Verify department budget before approval  
**Status**: ❌ Not implemented (budget tracking missing)

#### 6. DocumentationRequired
**Rule**: Supporting documents required for payments above threshold  
**Status**: ❌ Document attachment system not implemented

---

## 5. USER ROLE GAPS

### ✅ Implemented Roles
- ✅ REQUESTER
- ✅ APPROVER
- ✅ FINANCE_STAFF
- ✅ ACCOUNTING_HEAD
- ✅ DEPARTMENT_HEAD
- ✅ ADMIN
- ✅ SYSTEM_ADMIN

### ❌ Missing Roles
- ❌ HR_MANAGER - needed for personnel requests
- ❌ BUSINESS_MANAGER - exists in some contexts but not as distinct role
- ❌ ADMIN_STAFF - for ticket booking
- ❌ WAREHOUSE_STAFF - for material issuance
- ❌ CASHIER - for check disbursement tracking

**Action Required**: Update UserRole enum in backend and frontend

---

## 6. NOTIFICATION GAPS

### ✅ Implemented
- ✅ Basic notification infrastructure (not fully wired)

### ❌ Missing Notifications
- ❌ RequisitionSubmitted, RequisitionApproved, RequisitionRejected
- ❌ PaymentRequestSubmitted, PaymentRequestApproved
- ❌ TicketRequestSubmitted, TicketRequestApproved
- ❌ MaterialIssuanceRequested, MaterialIssuanceReady
- ❌ PersonnelRequestSubmitted, PersonnelRequestApproved
- ❌ CheckReady, CheckDisbursed

**Action Required**: Implement notification service with email/SMS/system alerts

---

## 7. BACKEND API GAPS

### ❌ Missing Controllers

#### 1. AdjustmentsController
**Endpoints Needed:**
- POST /api/adjustments - Create adjustment request
- GET /api/adjustments - List all adjustments
- GET /api/adjustments/{id} - Get adjustment details
- POST /api/adjustments/{id}/submit
- POST /api/adjustments/{id}/approve
- POST /api/adjustments/{id}/reject

#### 2. TicketsController
**Endpoints Needed:**
- POST /api/tickets - Create ticket request
- GET /api/tickets - List all ticket requests
- GET /api/tickets/{id} - Get ticket details
- POST /api/tickets/{id}/submit
- POST /api/tickets/{id}/note (Dept Manager)
- POST /api/tickets/{id}/approve
- POST /api/tickets/{id}/book
- POST /api/tickets/{id}/issue-ticket

#### 3. MaterialsController
**Endpoints Needed:**
- POST /api/materials - Create issuance slip
- GET /api/materials - List all issuance slips
- GET /api/materials/{id} - Get slip details
- POST /api/materials/{id}/submit
- POST /api/materials/{id}/approve
- POST /api/materials/{id}/issue
- POST /api/materials/{id}/receive

#### 4. PersonnelController
**Endpoints Needed:**
- POST /api/personnel-requests - Create request
- GET /api/personnel-requests - List requests
- GET /api/personnel-requests/{id} - Get details
- POST /api/personnel-requests/{id}/submit
- POST /api/personnel-requests/{id}/hr-review
- POST /api/personnel-requests/{id}/approve
- POST /api/personnel-requests/{id}/start-recruitment

#### 5. DepartmentsController
**Status**: ❌ Not implemented  
**Endpoints Needed:**
- GET /api/departments - List departments
- GET /api/departments/{id} - Get department details
- POST /api/departments - Create department (ADMIN only)
- PUT /api/departments/{id} - Update department
- DELETE /api/departments/{id} - Delete department

#### 6. BankAccountsController
**Status**: ❌ Not implemented  
**Endpoints Needed:**
- GET /api/bank-accounts - List bank accounts
- GET /api/bank-accounts/{id} - Get account details
- POST /api/bank-accounts - Create account (ADMIN only)
- PUT /api/bank-accounts/{id} - Update account
- DELETE /api/bank-accounts/{id} - Delete/deactivate account

#### 7. DocumentsController
**Status**: ❌ Not implemented  
**Endpoints Needed:**
- POST /api/documents/upload - Upload file
- GET /api/documents/{id} - Download file
- GET /api/documents/{entityType}/{entityId} - List entity attachments
- DELETE /api/documents/{id} - Delete attachment

#### 8. DashboardController / StatsController
**Status**: ❌ Not implemented  
**Endpoints Needed:**
- GET /api/dashboard/stats - Dashboard statistics
- GET /api/dashboard/pending-approvals - My pending approvals
- GET /api/dashboard/my-requests - My submitted requests

---

## 8. FRONTEND GAPS

### ❌ Missing Components

#### Views Needed:
1. **Adjustments Module**
   - AdjustmentList.tsx
   - CreateAdjustment.tsx
   - AdjustmentDetails.tsx

2. **Travel Module**
   - TicketList.tsx
   - CreateTicket.tsx
   - TicketDetails.tsx

3. **Materials Module**
   - MaterialIssuanceList.tsx
   - CreateMaterialIssuance.tsx
   - MaterialIssuanceDetails.tsx

4. **Personnel Module**
   - PersonnelRequestList.tsx
   - CreatePersonnelRequest.tsx
   - PersonnelRequestDetails.tsx

5. **Admin Module**
   - DepartmentManagement.tsx
   - BankAccountManagement.tsx
   - UserManagement.tsx
   - ApproverManagement.tsx

6. **Dashboard Enhancements**
   - Better statistics display
   - Pending approvals widget
   - Recent activity feed
   - Status charts/graphs

### ❌ Missing Services (Frontend)
- adjustmentService.ts
- ticketService.ts
- materialService.ts
- personnelService.ts
- documentService.ts (file upload/download)

---

## 9. DATABASE SCHEMA GAPS

### ❌ Missing Tables

1. **request_for_adjustments**
2. **adjustment_items**
3. **plane_ticket_requests**
4. **material_issuance_slips**
5. **material_items**
6. **personnel_requests**
7. **documents** (attachments)
8. **other_requests**

### 🟡 Tables Needing Updates

#### requisitions_for_payment
- Add 11 missing columns (see Entity Gaps section)

#### departments
- Add `department_type` enum column
- Add constraint on `head_of_department_id`

#### users
- Add missing roles to enum
- Add `middle_name`, `contact_number`, `birthday` (optional fields)

---

## 10. PRIORITY IMPLEMENTATION ROADMAP

### Phase 1: Critical Gaps (Complete Core Payment Flow)
**Timeline**: 2-3 days

1. ✅ **Update RequisitionForPayment Entity**
   - Add series_code, date_needed, particulars
   - Add revision tracking fields
   - Add business manager approval tracking
   - Add accounting/treasury date fields

2. ✅ **Implement Document Attachments**
   - Create documents table
   - DocumentsController with upload/download
   - Frontend file upload component
   - Link to RFPs

3. ✅ **Complete Payment Workflow**
   - Accounting clerk processing step
   - Treasury release step
   - Proper status transitions

4. ✅ **Implement DepartmentsController & BankAccountsController**
   - CRUD operations
   - Seed initial data
   - Frontend admin management

### Phase 2: Adjustments & Dashboard (1-2 days)
5. ✅ **Request For Adjustment Module**
   - Backend: Entity, Controller, Service
   - Frontend: Components for create/approve/list
   - Link to RFPs

6. ✅ **Enhanced Dashboard**
   - Dashboard stats API
   - Pending approvals widget
   - Better visualization

### Phase 3: Travel Management (2-3 days)
7. ✅ **Plane Ticket Request Module**
   - Backend: Entity with 26 fields
   - PlaneTicketRequestProcess implementation
   - Frontend: Ticket request forms
   - Department manager review step

### Phase 4: Materials Management (2-3 days)
8. ✅ **Material Issuance Module**
   - Backend: Entity, Process, Workflow
   - Warehouse location tracking
   - Frontend: Issuance slip creation
   - Serial number tracking

### Phase 5: HR Module (2-3 days)
9. ✅ **Personnel Request Module**
   - Backend: PersonnelRequest entity
   - HR review workflow
   - Budget tracking
   - Frontend: Position request forms

### Phase 6: Admin & Notifications (1-2 days)
10. ✅ **Admin Management Interface**
    - User management
    - Department management
    - Approver configuration
    - Bank account management

11. ✅ **Notification System**
    - Email notifications
    - System alerts
    - SMS notifications (optional)

---

## 11. TESTING GAPS

### ❌ Not Implemented
- Unit tests for services
- Integration tests for API endpoints
- E2E tests for workflows
- Load testing for concurrent approvals

**Action Required**: Add test projects for backend and frontend

---

## 12. SECURITY & VALIDATION GAPS

### 🟡 Partially Implemented
- ✅ JWT authentication
- ✅ Role-based authorization on controllers
- 🟡 Input validation (basic, needs FluentValidation)
- ❌ File upload validation (size, type, malware)
- ❌ Rate limiting
- ❌ Audit logging (who did what when)

---

## 13. DEPLOYMENT & INFRASTRUCTURE GAPS

### ❌ Not Implemented
- Docker containerization
- CI/CD pipeline
- Production database migration strategy
- Backup/restore procedures
- Monitoring and logging (Application Insights, Serilog)
- Environment configuration management

---

## SUMMARY

### Total Implementation Status
- **Entities**: 9/17 (53%) - 8 entities missing
- **Processes**: 2/8 (25%) - 6 processes missing
- **Workflows**: 1/5 (20%) - 4 workflows missing
- **Controllers**: 4/12 (33%) - 8 controllers missing
- **Frontend Modules**: 2/8 (25%) - 6 modules missing

### Immediate Next Steps
1. **Update RequisitionForPayment** with missing fields (series code, dates, revision tracking)
2. **Implement Document attachments** for file uploads
3. **Create DepartmentsController and BankAccountsController** with seed data
4. **Implement RequestForAdjustment** module (high business value)
5. **Build enhanced Dashboard** with proper statistics

### Long-term Roadmap
- Complete all 8 missing entities
- Implement all 6 missing processes
- Build 4 additional frontend modules
- Add notification system
- Implement comprehensive testing
- Production deployment infrastructure
