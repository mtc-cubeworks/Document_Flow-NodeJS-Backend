# Document Flow System - AI Coding Instructions

## Project Overview
Document Flow is a full-stack application with:
- **Frontend**: React + TypeScript + Vite, styled with Tailwind CSS and lucide-react icons
- **Backend**: ASP.NET Core Web API (.NET 8+) with Clean Architecture
- **Database**: PostgreSQL with Entity Framework Core
- **Auth**: JWT-based authentication

The system manages requisition slips, payment requests, check vouchers, and checks with multi-level approval workflows.

**CRITICAL**: This system is modeled using the Unified Enterprise Modeling Framework (UEMF) DSL. There are TWO authoritative system models:

1. **Document Flow Model v2** (`document-flow-model-v2.ueml`) - Original comprehensive model
2. **Mactan Rock Industries Model v1.0.3** (`MactanRockIndustries_v1.0.3.ueml`) - Focused operational model

When implementing or extending features, always:
1. Reference the appropriate UEMF model for process flows, business rules, and entity relationships
2. Ensure code implementation aligns with the defined workflows and state transitions
3. Maintain consistency between the model and implementation
4. For Mactan Rock-specific features, prioritize the MactanRockIndustries model

**Model Versions**:
- Document Flow v2 (November 14, 2025) - Based on actual forms and expanded requirements
- Mactan Rock Industries v1.0.3 (November 15, 2025) - Operational workflows and forms

## Architecture & Key Patterns

### Backend Architecture (C# Web API)
- **Clean Architecture**: Organized into API, Application, Domain, and Infrastructure layers
- **Domain Layer**: Entities, enums, interfaces (matches UEML model)
- **Application Layer**: DTOs, service interfaces, business logic, validation
- **Infrastructure Layer**: EF Core repositories, database context, external services
- **API Layer**: Controllers, middleware, filters, Swagger configuration
- **Dependency Injection**: All services registered in `Program.cs`
- **Authentication**: JWT bearer tokens with role-based authorization

### Frontend Structure
- **No Router**: Uses state-based navigation (`currentView`, `subView`, `selectedId`) in `App.tsx` instead of React Router
- **Navigation Pattern**: `setCurrentView('payments')` → `setSubView('create')` → `setSelectedId(id)` for drill-down UIs
- **Global State**: Single `AuthContext` for user/profile state; no Redux/Zustand
- **Component Pattern**: List → Create/Details → Back navigation via callbacks (`onBack`, `onSuccess`)

### API Integration
- **HTTP Client**: Axios configured in `src/lib/api.ts` with base URL and interceptors
- **Authentication**: JWT token stored in localStorage, attached to requests via interceptor
- **Service Layer**: All API calls in `src/services/` - components never call API directly
- **Error Handling**: Centralized error interceptor handles 401 (redirect to login), 403 (show error), 500 (log)
- **Response Types**: All API responses match TypeScript types in `src/types/`

### Data Flow & Services

**Backend (C# Web API)**:
- **RequisitionService**: Handles requisition slips with line items, approval routing
- **PaymentService**: Manages payment requests → check vouchers → checks lifecycle
- **ApprovalService**: Processes approval workflows, validates approval hierarchy
- **UserService**: User authentication, profile management, role-based access
- **Document Generation**: Auto-generated document numbers using sequence or timestamp
- **Unit of Work Pattern**: Ensures transactional consistency across entities

**Frontend (TypeScript)**:
- **requisitionService.ts**: HTTP client wrapper for `/api/requisitions` endpoints
- **paymentService.ts**: HTTP client wrapper for `/api/payments`, `/api/vouchers`, `/api/checks`
- **authService.ts**: Login, register, token refresh, user profile endpoints
- **Approval Workflow**: Status transitions trigger API calls that create `approval_records`

### Type System (`src/types/index.ts`)
- Comprehensive TypeScript types mirror database schema exactly
- Status enums: `RequisitionStatus`, `PaymentStatus`, `CVStatus`, `CheckStatus`, `UserRole`
- All entities include nested relations (e.g., `RequisitionSlip.requester?: User`, `items?: RequestItem[]`)

### Authentication & Authorization

**Backend (C# Web API)**:
- **JWT Authentication**: Token issued on login, contains userId, email, role claims
- **Token Expiry**: Access token (15 min), Refresh token (7 days) stored in database
- **Authorization**: `[Authorize(Roles = "ADMIN,SYSTEM_ADMIN")]` attributes on controllers
- **Password Hashing**: BCrypt or ASP.NET Core Identity for secure password storage
- **Role-Based Access**: User roles: REQUESTER, APPROVER, FINANCE_STAFF, ACCOUNTING_HEAD, DEPARTMENT_HEAD, ADMIN, SYSTEM_ADMIN

**Frontend (React)**:
- `AuthContext.tsx` manages JWT token + user profile state
- Token stored in `localStorage`, automatically attached to API requests
- Profile loaded on app init if valid token exists
- Automatic logout on 401 response from API
- Default admin: `admin@df.com` / `1qaz2wsx` (seeded in database)

## Database Schema Key Points
- **PostgreSQL**: Direct connection, no RLS (authorization handled in C# API)
- **Entity Framework Core**: Code-first migrations in `Infrastructure/Migrations/`
- **UUID Primary Keys**: All entities use `Guid` (PostgreSQL `uuid` type)
- **Timestamps**: `CreatedAt`, `UpdatedAt` on all entities (configured in `DbContext`)
- **Foreign Keys**: Extensive use with cascading deletes configured via Fluent API
- **Approval Tracking**: `ApprovalRecords` table with polymorphic `EntityType` + `EntityId`
- **Connection String**: Configured in `appsettings.json` or environment variables
- **Database Context**: `DocumentFlowDbContext` in `Infrastructure/Data/`

## Development Workflow

### Running the App

**Backend (C# Web API)**:
```bash
cd DocumentFlow.API
dotnet restore                    # Restore NuGet packages
dotnet ef database update         # Apply migrations to PostgreSQL
dotnet run                        # Start API (https://localhost:5001)
dotnet watch run                  # Hot reload during development
dotnet test                       # Run unit tests
```

**Frontend (React + Vite)**:
```bash
cd client                         # or root frontend directory
npm install                       # Install dependencies
npm run dev                       # Start dev server (http://localhost:5173)
npm run build                     # Production build
npm run typecheck                 # TypeScript validation
npm run lint                      # ESLint check
```

### Environment Setup

**Backend (`appsettings.json` or `appsettings.Development.json`)**:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=document_flow;Username=postgres;Password=yourpassword"
  },
  "JwtSettings": {
    "Secret": "your-256-bit-secret-key-here",
    "Issuer": "DocumentFlowAPI",
    "Audience": "DocumentFlowClient",
    "ExpiryMinutes": 15
  }
}
```

**Frontend (`.env`)**:
```
VITE_API_BASE_URL=http://localhost:5001/api
```

### Adding New Features
1. **New Document Type**: Add to `types/index.ts` → create service in `services/` → add component in `components/` → wire to `App.tsx` navigation
2. **New Status**: Add to relevant status enum → update service transition logic → update UI status badges
3. **New Table**: Create migration SQL → add types to `types/index.ts` → implement RLS policies → create service layer

## Code Conventions

### Component Patterns
- Props interface defined inline or above component
- Loading states: `const [loading, setLoading] = useState(true|false)`
- Error handling: Try/catch with console.error, show user-friendly messages
- Tailwind classes: Inline, no CSS modules (see `index.css` for base styles)

### Service Layer Conventions (C# Backend)
- **Dependency Injection**: Services injected via constructor with interface types
- **Current User**: Access via `IHttpContextAccessor` → `User.FindFirst(ClaimTypes.NameIdentifier)`
- **Exception Handling**: Throw domain exceptions (e.g., `NotFoundException`, `UnauthorizedException`), handled by middleware
- **Async/Await**: All service methods async, return `Task<T>` or `Task<IEnumerable<T>>`
- **Transaction Pattern**: Use `IUnitOfWork` to wrap multiple repository operations
- **Validation**: FluentValidation for DTOs, throw `ValidationException` on failure
- **Mapping**: AutoMapper for Entity ↔ DTO conversions

### Service Layer Conventions (Frontend)
- **Error Handling**: Try/catch with console.error, show user-friendly messages
- **Return typed data**: All API responses typed with TypeScript interfaces
- **Loading states**: Manage with `useState` in components

### UI Patterns
- Lucide React icons consistently used (e.g., `<FileText />`, `<DollarSign />`)
- Status badges: Color-coded with Tailwind (`bg-emerald-50 text-emerald-700` for approved, etc.)
- Buttons: Primary actions use `bg-slate-900 text-white`, secondary use `bg-white border border-slate-300`
- Forms: Grid layout with `grid grid-cols-1 md:grid-cols-2 gap-6`

## Common Tasks

### Backend: Adding a New Entity
1. Create domain entity in `Domain/Entities/` (inherits from `BaseEntity`)
2. Add `DbSet<TEntity>` to `DocumentFlowDbContext`
3. Configure entity with Fluent API in `Infrastructure/Configurations/`
4. Create migration: `dotnet ef migrations add AddEntityName`
5. Apply migration: `dotnet ef database update`
6. Create DTOs in `Application/DTOs/`
7. Create repository interface and implementation
8. Create service interface and implementation
9. Register services in `Program.cs`
10. Create controller in `API/Controllers/`

### Backend: Adding a New API Endpoint
1. Create DTO for request/response in `Application/DTOs/`
2. Add method to service interface and implementation
3. Add controller action with proper HTTP verb attribute (`[HttpGet]`, `[HttpPost]`, etc.)
4. Add authorization attribute if needed: `[Authorize(Roles = "ADMIN")]`
5. Document with XML comments for Swagger
6. Add validation with FluentValidation

### Frontend: Creating a New List View
- Load data in `useEffect` with API call → map over items → display in cards/table
- Include search/filter state if needed
- Action buttons: "Create New", "View Details" callbacks
- Handle loading and error states

### Implementing New Status Transitions

**Backend**:
- Define allowed transitions in domain service
- Validate transition is allowed before updating
- Create approval record on each transition
- Update entity status + `CurrentApprovalLevel` in transaction
- Handle rejection/cancellation by reverting to previous state

**Frontend**:
- Call API endpoint for status transition
- Optimistically update UI or refetch data
- Show success/error notifications

## Gotchas & Important Notes

**Backend**:
- **Entity Tracking**: Be aware of EF Core entity tracking; use `.AsNoTracking()` for read-only queries
- **DateTime**: Always use `DateTime.UtcNow` for consistency, store as UTC in database
- **Guid vs String**: Primary keys are `Guid` in C#, serialized as strings in JSON/TypeScript
- **Async All The Way**: Avoid blocking calls (`.Result`, `.Wait()`), always use `await`
- **Circular References**: Use DTOs to prevent JSON serialization issues with navigation properties

**Frontend**:
- **No `react-router-dom`**: All navigation is state-based in App.tsx
- **API Base URL**: Configured via `VITE_API_BASE_URL` env variable, defaults to localhost:5001
- **Profile Loading**: AuthContext loads profile after token validation, components must handle `loading` state
- **Token Expiry**: Implement token refresh logic in API interceptor
- **Tailwind Config**: Uses default config with minimal customization in `tailwind.config.js`

**Integration**:
- **CORS**: Backend must enable CORS for frontend origin in `Program.cs`
- **Date Serialization**: Backend sends ISO 8601 strings, frontend parses with `new Date()`
- **File Uploads**: Use multipart/form-data, max size configured in backend

## UEMF Model Reference (document-flow-model-v2.ueml)

### Model Structure Overview
The system is formally modeled using UEMF DSL v2 with these key components:

**Entities**: Core domain objects including:
- **Payment Flow**: RequisitionSlip, RequestItem, RequisitionForPayment, CheckVoucher, Check
- **Adjustments**: RequestForAdjustment, AdjustmentItem
- **Travel**: PlaneTicketRequest
- **Materials**: MaterialIssuanceSlip, MaterialItem
- **HR**: PersonnelRequest
- **Core**: User, Department, Approver, ApprovalRecord, Document, BankAccount, OtherRequest

**Processes**: State machines defining lifecycle flows:
- RequisitionSlipProcess, RequisitionForPaymentProcess, CheckDisbursementProcess
- RequestForAdjustmentProcess, PlaneTicketRequestProcess
- MaterialIssuanceProcess, PersonnelRequestProcess, OtherRequestProcess

**Workflows**: Multi-actor sequential workflows:
- StandardRequisitionWorkflow, PaymentRequestWorkflow
- PlaneTicketRequestWorkflow, MaterialIssuanceWorkflow, PersonnelRequestWorkflow

**Business Rules**: Constraints and approval logic:
- ApprovalHierarchyRule, DepartmentHeadApproval, BusinessManagerApprovalRequired
- FinanceVerification, CheckSignatoryApproval, BudgetLimitCheck
- DocumentationRequired, SeriesCodeValidation, TicketApprovalByDeptManager
- MaterialIssuanceApproval, PersonnelRequestHRReview

**Notifications**: Event-driven alerts for all major entities and state transitions

### Key Process Flows (UEMF State Machines)

#### RequisitionSlipProcess States
```
CreateRequisition → Draft → ValidateRequisition → PendingApproval → 
CheckNextApprover → Approved → Completed
                                    ↓
                                Rejected/Cancelled (terminal)
```

**Implementation Mapping**:
- UEMF states map to `RequisitionStatus` enum values
- State transitions trigger `approval_records` creation
- `CheckNextApprover` logic uses `current_approval_level` column

#### RequisitionForPaymentProcess States (Updated v2)
```
CreateRFP → DraftRFP → ValidateRFP → PendingRFPApproval → 
AccountingClerkProcessing → TreasuryRelease → CompletedPayment
                                    ↓
                                RejectedRFP/CancelledRFP (terminal)
```

**Implementation Mapping**:
- RFP must include `seriesCode` (S/U/G), `dateNeeded`, `requestingDepartment`
- `AccountingClerkProcessing` state → Accounting Date Clerk issues payment documentation
- `TreasuryRelease` state → Treasury staff releases payment
- Status transitions: DRAFT → SUBMITTED → APPROVED → CV_GENERATED → CHECK_ISSUED → DISBURSED

**New Entities from v2 Model**:
1. **RequestForAdjustment**: Handles adjustments to RFP amounts after approval
2. **PlaneTicketRequest**: Employee travel booking with passenger details, trip type, departure/return info
3. **MaterialIssuanceSlip**: Warehouse material issuance with project tracking
4. **PersonnelRequest**: Hiring/staffing requests with job requirements and budget approval

### Business Rules Implementation

#### ApprovalHierarchyRule
```ueml
when: "A requisition or payment is submitted"
condition: amount > approver.approvalLimit
then: "Route to next level approver"
```
**Code Location**: `requisitionService.ts` / `paymentService.ts` approve functions
**Implementation**: Compare request amount against `approvers.approval_limit`, increment `current_approval_level`

#### DepartmentHeadApproval
```ueml
condition: requester.department == department
then: "Route to department head for approval"
```
**Code Location**: Service layer approval routing
**Implementation**: Query `departments.head_of_department_id`, create approval record with appropriate level

#### BudgetLimitCheck
```ueml
condition: totalAmount > department.budgetLimit
then: "Escalate to higher authority"
```
**Implementation Note**: Currently not enforced in code - TODO for budget validation

### Workflow to Code Mapping

#### PaymentRequestWorkflow (10 steps)
1. **PaymentRequestSubmission** → `paymentService.createRequisitionForPayment()`
2. **DepartmentHeadApproval** → `paymentService.approvePaymentRequest()` (level 1)
3. **FinanceVerification** → `paymentService.approvePaymentRequest()` (level 2)
4. **AccountingHeadApproval** → `paymentService.approvePaymentRequest()` (level 3)
5. **CVGeneration** → `paymentService.generateCheckVoucher()` (status: CV_GENERATED)
6. **CVVerification** → `paymentService.verifyCheckVoucher()`
7. **AuthorizedSignatory** → `paymentService.approveCheckVoucher()`
8. **CheckIssuance** → `paymentService.issueCheck()` (status: CHECK_ISSUED)
9. **CheckDisbursement** → `paymentService.disburseCheck()` (status: DISBURSED)
10. **RecordKeeping** → Automatic via `approval_records` table

### UEMF DSL Syntax Reference

When extending the model, follow this syntax:

**Entity Definition**:
```ueml
entity EntityName {
    id: string
    fieldName: type
    relation: RelatedEntity
    collection: list<ItemType>
}
```

**Process Definition**:
```ueml
process ProcessName {
    name: "Display Name"
    start InitialState
    
    state StateName {
        description: "What happens here"
        on event -> NextState
        terminal: true  // if final state
    }
}
```

**Workflow Definition**:
```ueml
workflow WorkflowName {
    step 1: StepName {
        actor: RoleName
        action: "Description"
        input: EntityType
        output: EntityType
        condition: expression
    }
}
```

**Business Rule**:
```ueml
rule RuleName {
    description: "Rule purpose"
    when: "Trigger condition"
    condition: expression
    then: "Action to take"
}
```

**Notification**:
```ueml
notification NotificationName {
    trigger: Entity.field == VALUE
    recipients: [role_list]
    template: "Message with {placeholders}"
    channel: [EMAIL, SMS, SYSTEM]
}
```

### Type Mappings (UEML → TypeScript)

| UEML Type | TypeScript Type | Database Type |
|-----------|-----------------|---------------|
| `string` | `string` | `text` |
| `number` | `number` | `integer` |
| `decimal` | `number` | `decimal(15,2)` |
| `boolean` | `boolean` | `boolean` |
| `date` | `string` (ISO date) | `date` |
| `timestamp` | `string` (ISO datetime) | `timestamptz` |
| `list<T>` | `T[]` | Foreign key relation |
| `T?` | `T \| null` | Nullable column |

### Implementing New Features from UEMF Model

1. **Adding New Entity**:
   - Define in `document-flow-model.ueml` entity block
   - Add TypeScript interface to `src/types/index.ts`
   - Create migration SQL in `supabase/migrations/`
   - Implement service layer in `src/services/`

2. **Adding New Process State**:
   - Update process definition in UEML model
   - Add status to relevant enum in `types/index.ts`
   - Implement transition logic in service layer
   - Update UI components to handle new state

3. **Adding New Workflow Step**:
   - Define workflow step in UEML model
   - Implement service method for the step
   - Add approval level if needed
   - Update UI to reflect new step in approval history

4. **Implementing Business Rule**:
   - Define rule in UEML model
   - Add validation logic in service layer
   - Throw errors with descriptive messages when rule violated
   - Update UI to show rule constraints

### Model-Code Consistency Checks

When modifying the system, verify:
- ✓ All UEML entity fields exist in TypeScript types and database schema
- ✓ All UEML process states are represented in status enums
- ✓ All UEML state transitions have corresponding service methods
- ✓ All UEML business rules are enforced in code or database constraints
- ✓ All UEML notifications have trigger logic implemented

### UEMF Model Locations
There are two canonical models:

1. **Document Flow Model**: `/Users/marlonceniza/Documents/VS Code Projects/UEML/document-flow-model-v2.ueml`
   - Comprehensive system model with all entities, processes, and workflows
   - Use for core payment flow, requisitions, check vouchers, and approval hierarchies

2. **Mactan Rock Industries Model**: `/Users/marlonceniza/Documents/Mactan Rock/MactanRockIndustries_v1.0.3.ueml`
   - Focused operational model for Mactan Rock-specific processes
   - Use for adjustment requests, material issuance, plane tickets, cash advances, personnel requests
   - Includes dynamic workflow management capabilities

Always reference the appropriate model when implementing or extending system functionality.

## Mactan Rock Industries Model Reference (v1.0.3)

### Model Overview
The Mactan Rock Industries model (v1.0.3, updated November 15, 2025) defines operational workflows and forms specific to Mactan Rock Industries operations. This model complements the Document Flow model with focused processes.

### Key Entities

**Workflow Management**:
- **WorkflowManager**: Dynamic workflow configuration with assigned forms
  - Fields: workflow_name, description, status (ACTIVE/INACTIVE), assigned_forms
  - Indexes: idx_workflow_manager_name
  - Relationships: workflows (list<Workflow>)

**Operational Forms**:

1. **AdjustmentRequest** (RFA - Request for Adjustment):
   - Fields: requested_by, date_requested, purpose_of_adjustment, details_of_adjustment, amount_adjusted, approved_by, business_manager, rfa_number (unique)
   - Status: PENDING, APPROVED, REJECTED
   - Validation: amount_adjusted must be positive
   - Indexes: idx_adjustment_request_rfa_number
   - **Implementation Status**: ✅ Implemented in Document Flow system

2. **MaterialIssuanceSlip**:
   - Fields: charged_to, project_number, date, items (list<MaterialItem>)
   - Relationships: issued_by, approved_by, received_by
   - Indexes: idx_material_issuance_date
   - **Implementation Status**: ✅ Implemented in Document Flow system

3. **MaterialItem**:
   - Fields: description, uom (unit of measure), required_quantity, issued_quantity, remarks
   - Relationship: material_issuance (MaterialIssuanceSlip)

4. **PlaneTicketRequest**:
   - Fields: first_name, middle_name, family_name, contact_number, charge_to, trip_type, departure, return, baggage, purpose_of_travel, prepared_by, approved_by
   - Validation: contact_number must be valid phone number
   - Indexes: idx_plane_ticket_request
   - **Implementation Status**: ⏳ Pending implementation

5. **CashAdvanceAgreement**:
   - Fields: employee_name, cash_advance_amount, repayment_amount, signed_date
   - Validation: cash_advance_amount and repayment_amount must be positive
   - Indexes: idx_cash_advance_agreement
   - **Implementation Status**: ⏳ Pending implementation

6. **PersonnelRequest**:
   - Fields: position, number_of_personnel, type_of_employment, qualifications (list), duties_and_responsibilities (list), requested_by, approved_by
   - Indexes: idx_personnel_request_position
   - **Implementation Status**: ✅ Implemented in Document Flow system (enhanced with 28 fields)

7. **RequisitionSlip**:
   - Fields: date_requested, date_needed, items (list<RequisitionItem>)
   - Relationships: requisitioned_by, approved_by
   - Indexes: idx_requisition_slip_date
   - **Implementation Status**: ✅ Implemented in Document Flow system

8. **RequisitionItem**:
   - Fields: quantity, unit, particulars, purpose
   - Relationship: requisition_slip (RequisitionSlip)

9. **RequestForPayment**:
   - Fields: date_requested, date_needed, payee, particulars, amount
   - Validation: amount must be positive
   - Relationships: requisitioned_by, approved_by
   - Indexes: idx_request_for_payment
   - **Implementation Status**: ✅ Implemented in Document Flow system (as RequisitionForPayment)

### Enums

**AdjustmentStatus**:
- PENDING: "Pending"
- APPROVED: "Approved"
- REJECTED: "Rejected"

**WorkflowStatus**:
- ACTIVE: "Active"
- INACTIVE: "Inactive"

### Processes

**WorkflowEditingProcess**:
Process for editing existing workflows dynamically.

```
SelectWorkflow → EditWorkflowDetails → SaveChanges → NotifyCompletion
```

Steps:
1. **SelectWorkflow**: Admin selects a workflow from the list
2. **EditWorkflowDetails**: Admin modifies workflow steps and assignments
3. **SaveChanges**: System persists updated workflow
4. **NotifyCompletion**: System sends notification of updates

**Implementation Note**: Dynamic workflow editing is not yet implemented in Document Flow system.

### Workflows

**DynamicWorkflowManagement**:
- Description: Workflow for managing and editing dynamic workflows
- Roles: [Admin]
- Flow: start → SelectWorkflow → EditWorkflowDetails → SaveChanges → NotifyCompletion → end
- **Implementation Status**: ⏳ Pending implementation

**AdjustmentRequestWorkflow**:
- Description: Workflow for submitting and approving adjustment requests
- Roles: [Employee, BusinessManager]
- Flow: start → FillAdjustmentDetails → ApprovalProcess → NotifyRequester → end
- **Implementation Status**: ✅ Implemented (simplified approval process)

### Business Rules

**AutoApproveLowAmountAdjustments**:
- Description: Automatically approve adjustments under a certain amount
- Condition: `adjustment_request.amount_adjusted < 1000`
- Action: Set adjustment_request.status to 'APPROVED'
- Priority: 1
- **Implementation Status**: ⏳ Not implemented (could be added to AdjustmentService)

### Implementation Mapping (Mactan Rock → Document Flow)

**Implemented Features**:
1. ✅ **AdjustmentRequest** → `RequestForAdjustment` entity (28 fields, full workflow)
2. ✅ **MaterialIssuanceSlip** → `MaterialIssuanceSlip` entity (with MaterialItem line items)
3. ✅ **PersonnelRequest** → `PersonnelRequest` entity (enhanced with 28 fields, 9 statuses)
4. ✅ **RequisitionSlip** → `RequisitionSlip` entity (with RequestItem line items)
5. ✅ **RequestForPayment** → `RequisitionForPayment` entity (full payment lifecycle)

**Pending Implementation**:
1. ⏳ **PlaneTicketRequest** - Travel booking system
2. ⏳ **CashAdvanceAgreement** - Employee cash advance management
3. ⏳ **WorkflowManager** - Dynamic workflow configuration UI
4. ⏳ **WorkflowEditingProcess** - Runtime workflow editing capabilities
5. ⏳ **AutoApproveLowAmountAdjustments** rule - Automated approval logic

### Mactan Rock Model Usage Guidelines

When implementing Mactan Rock-specific features:

1. **Entity Mapping**: Match entity fields from UEML model exactly
   - Use snake_case in database, PascalCase in C# entities, camelCase in TypeScript
   - Preserve validation rules (e.g., positive amounts, required fields)
   - Maintain indexes as specified in model

2. **Workflow Implementation**: Follow process flow definitions
   - Implement each step as a service method
   - Maintain actor/role restrictions
   - Add state transitions as defined in workflows

3. **Business Rules**: Enforce rules in service layer
   - Validate conditions before state transitions
   - Implement priority-based rule execution
   - Log rule execution for audit trails

4. **Status Enums**: Use exact enum values from model
   - AdjustmentStatus: PENDING, APPROVED, REJECTED
   - WorkflowStatus: ACTIVE, INACTIVE

5. **Relationships**: Preserve entity relationships
   - Use navigation properties in EF Core
   - Configure cascade rules appropriately
   - Index foreign key columns for performance

### Next Features (Mactan Rock Roadmap)

**Phase 1 (Completed - November 14-15, 2025)**:
- ✅ Adjustment Requests (RFA)
- ✅ Material Issuance Slips
- ✅ Personnel Requests
- ✅ Requisition Slips
- ✅ Request for Payment

**Phase 2 (Completed - November 16, 2025)**:
- ✅ Personnel Request (Days 8-10)
  - 28 comprehensive fields (employee info, position details, qualifications, job requirements)
  - 9 workflow states (DRAFT → SUBMITTED → REVIEWED → SHORTLISTED → INTERVIEWED → SELECTED → APPROVED → REJECTED → CANCELLED)
  - Role-based actions (submit, review, shortlist, interview, select, approve)
  - Full CRUD operations + workflow management
  - Frontend: List, Create, Details components with status filtering

**Phase 3 (Completed - November 17, 2025)**:
- ✅ Plane Ticket Request (Days 11-12)
  - **Backend**: 33 fields (passenger info, travel details, booking info, workflow tracking)
  - **Backend**: 6 workflow states (DRAFT → SUBMITTED → APPROVED → BOOKED | REJECTED | CANCELLED)
  - **Backend**: PlaneTicketRequestService (12 methods, auto-generates PT-{timestamp} numbers)
  - **Backend**: PlaneTicketRequestsController (11 endpoints)
  - **Frontend**: PlaneTicketRequestList (7 status filter tabs, 4 statistics cards, booking status display)
  - **Frontend**: CreatePlaneTicketRequest (3 sections, conditional round-trip fields, validation)
  - **Frontend**: PlaneTicketRequestDetails (role-based workflow actions: submit/approve/reject/book/cancel)
  - **Features**: Trip type selection, departure/return booking, baggage tracking, booking reference management

- ✅ Cash Advance Agreement (Days 13-14)
  - **Backend**: 25 fields (employee info, agreement details, disbursement info, repayment tracking)
  - **Backend**: 8 workflow states (DRAFT → SUBMITTED → APPROVED → DISBURSED → REPAYING → COMPLETED | REJECTED | CANCELLED)
  - **Backend**: CashAdvanceAgreementService (15 methods, auto-generates CA-{timestamp} numbers, automatic balance calculation)
  - **Backend**: CashAdvanceAgreementsController (13 endpoints)
  - **Frontend**: CashAdvanceList (8 status filter tabs, 5 statistics cards, repayment progress bars)
  - **Frontend**: CreateCashAdvance (employee selection, amount validation, repayment terms)
  - **Frontend**: CashAdvanceDetails (disbursement tracking, repayment recording with progress visualization)
  - **Features**: Automatic repayment balance calculation, auto-transitions (DISBURSED → REPAYING → COMPLETED), repayment history tracking

**Phase 3 Implementation Details**:
- Database: 2 new tables (`plane_ticket_requests`, `cash_advance_agreements`) with 8 indexes total
- Manual SQL migrations created and successfully applied via psql
- HttpContextAccessor registered in DI container for current user context access
- Frontend routing integrated into App.tsx with state-based navigation
- Navigation menu updated with Plane and Banknote icons
- Both features following established pattern from Personnel Request implementation
- Total: 24 new API endpoints, 6 new frontend components, 26 service methods

**Phase 4 (Next)**:
- ⏳ Dynamic Workflow Manager (Days 15-17)
  - UI for workflow configuration
  - Drag-and-drop workflow designer
  - Form assignment to workflows
  - Workflow activation/deactivation
  - Runtime workflow editing

- ⏳ Advanced Business Rules Engine (Days 18-20)
  - Rule configuration UI
  - Priority-based rule execution
  - Conditional auto-approvals
  - Budget limit validation
  - Multi-level approval routing
