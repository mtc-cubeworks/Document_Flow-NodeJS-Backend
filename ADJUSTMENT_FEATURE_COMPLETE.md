# Adjustment Request Feature - Implementation Complete

## Phase 1 - Day 1-3 Implementation

### Overview
Successfully implemented the **Adjustment Request (RFA)** feature as the first item in Phase 1 of the Mactan Rock Industries gap analysis implementation plan.

### Implementation Date
November 17, 2024

### Feature Description
The Adjustment Request feature allows users to submit requests for payment adjustments with automatic approval for amounts under $1,000 and manual approval workflow for amounts >= $1,000.

---

## Backend Implementation

### 1. Domain Layer

**AdjustmentStatus.cs** (`DocumentFlow.Domain/Enums/`)
```csharp
public enum AdjustmentStatus
{
    PENDING = 0,
    APPROVED = 1,
    REJECTED = 2
}
```

**AdjustmentRequest.cs** (`DocumentFlow.Domain/Entities/`)
- Properties: Id, RfaNumber, RequestDate, RequestedById, DepartmentId, Purpose, Details, AmountAdjusted, BusinessManagerId, Status, ApprovedById, ApprovedDate
- Navigation properties: RequestedBy (User), BusinessManager (User), ApprovedBy (User), Department

### 2. Infrastructure Layer

**Database Migration: `20251117071144_AddAdjustmentRequests.cs`**
- Created `adjustment_requests` table
- Indexes:
  - Unique index on `rfa_number`
  - Index on `status`
  - Index on `requested_by_id`
  - Index on `business_manager_id`
  - Index on `approved_by_id`
  - Index on `department_id`
- Foreign keys with RESTRICT delete behavior

**AdjustmentRequestConfiguration.cs**
- EF Core entity configuration
- Snake_case column names
- Decimal precision for amounts
- Required/optional field configuration

**AdjustmentService.cs** (`DocumentFlow.Infrastructure/Services/`)
- **Auto-approval logic**: Adjustments < $1,000 are automatically approved
- CRUD operations: Create, GetAll, GetById, GetByRequester, GetPending
- Approval workflow: Approve, Reject
- Automatic RFA number generation: `RFA-{timestamp}`

### 3. Application Layer

**DTOs:**
- `AdjustmentRequestDto.cs`: Response DTO with all fields
- `CreateAdjustmentRequest.cs`: Create request DTO
- `ApproveRejectAdjustmentRequest.cs`: Approval/rejection DTOs

**Interface:**
- `IAdjustmentService.cs`: Service contract

### 4. API Layer

**AdjustmentsController.cs** (`DocumentFlow.API/Controllers/`)

**Endpoints:**
- `GET /api/adjustments` - Get all adjustment requests
- `GET /api/adjustments/{id}` - Get adjustment by ID
- `GET /api/adjustments/requester/{requesterId}` - Get by requester
- `GET /api/adjustments/pending` - Get pending adjustments
- `POST /api/adjustments` - Create new adjustment
- `POST /api/adjustments/{id}/approve` - Approve adjustment
- `POST /api/adjustments/{id}/reject` - Reject adjustment

**Authorization:**
- All endpoints require JWT authentication
- Approve/Reject actions check user role

---

## Frontend Implementation

### 1. Type System

**Types Added** (`src/types/index.ts`):
```typescript
export type AdjustmentStatus = 'PENDING' | 'APPROVED' | 'REJECTED';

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
```

### 2. Service Layer

**adjustmentService.ts** (`src/services/`):
- HTTP client wrapper for all adjustment endpoints
- TypeScript interfaces for request/response data
- Error handling via axios interceptors

### 3. Components

**AdjustmentList.tsx** (`src/components/adjustments/`):
- Displays all adjustment requests in card layout
- Status filtering: All, Pending, Approved, Rejected
- Status badges with color coding
- Auto-approval indicator for amounts < $1,000
- Statistics summary (pending/approved/rejected counts)

**CreateAdjustment.tsx** (`src/components/adjustments/`):
- Form with fields: Purpose, Details, Amount, Business Manager (optional)
- Real-time auto-approval indicator
- Business manager selector (filtered to APPROVER role)
- Amount validation (must be > 0)
- Summary section with approval preview

**AdjustmentDetails.tsx** (`src/components/adjustments/`):
- View adjustment details
- Approve/Reject actions (for APPROVER role only)
- Rejection reason input dialog
- Status badges and auto-approval indicator
- Audit trail (requested by, approved by, dates)

### 4. Navigation Integration

**App.tsx**:
- Added adjustment routes with state management
- Subviews: list, create, details
- Navigation callbacks: onCreateNew, onViewDetails, onBack

**DashboardLayout.tsx**:
- Added "Adjustment Requests" menu item
- Icon: RefreshCw (lucide-react)
- Position: After Payment Requests, before Check Vouchers

---

## Business Rules

### Auto-Approval Logic
- **Threshold**: $1,000 (configurable in `appsettings.json`)
- **Behavior**: 
  - Amount < $1,000 → Status set to APPROVED automatically
  - Amount >= $1,000 → Status set to PENDING, requires manual approval

### Configuration
```json
{
  "BusinessRules": {
    "AdjustmentAutoApproval": {
      "Threshold": 1000
    }
  }
}
```

### Approval Workflow
1. User creates adjustment request
2. System checks amount against threshold
3. If < threshold: Auto-approve, set approved_by_id to system
4. If >= threshold: Set status to PENDING
5. Approver manually approves or rejects
6. On approval: Set status to APPROVED, record approver and timestamp
7. On rejection: Set status to REJECTED, record reason

---

## Testing Scenarios

### Test Case 1: Auto-Approval
1. Login as any user
2. Navigate to Adjustment Requests
3. Create new adjustment with amount < $1,000 (e.g., $500)
4. Submit
5. **Expected**: Request auto-approved, status shows "APPROVED" with "AUTO-APPROVED" badge

### Test Case 2: Manual Approval Required
1. Create adjustment with amount >= $1,000 (e.g., $2,500)
2. Submit
3. **Expected**: Request created with status "PENDING"
4. Login as APPROVER role user
5. View adjustment details
6. **Expected**: Approve/Reject buttons visible
7. Click Approve
8. **Expected**: Status changes to "APPROVED"

### Test Case 3: Rejection Workflow
1. Create adjustment with amount >= $1,000
2. Login as APPROVER
3. View adjustment details
4. Click Reject
5. Enter rejection reason
6. Confirm rejection
7. **Expected**: Status changes to "REJECTED", reason recorded

### Test Case 4: Business Manager Assignment
1. Create adjustment
2. Select business manager from dropdown
3. Submit
4. **Expected**: Business manager linked to request, visible in details

---

## API Testing

### Create Adjustment (Auto-Approved)
```bash
curl -X POST http://localhost:5050/api/adjustments \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "purpose": "Test auto-approval",
    "details": "This should be auto-approved",
    "amountAdjusted": 500,
    "businessManagerId": null
  }'
```

**Expected Response:**
```json
{
  "id": "...",
  "rfa_number": "RFA-20241117...",
  "status": "APPROVED",
  "amount_adjusted": 500,
  ...
}
```

### Create Adjustment (Requires Approval)
```bash
curl -X POST http://localhost:5050/api/adjustments \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "purpose": "Large adjustment",
    "details": "This requires manual approval",
    "amountAdjusted": 2500
  }'
```

**Expected Response:**
```json
{
  "id": "...",
  "rfa_number": "RFA-20241117...",
  "status": "PENDING",
  "amount_adjusted": 2500,
  ...
}
```

### Get Pending Adjustments
```bash
curl -X GET http://localhost:5050/api/adjustments/pending \
  -H "Authorization: Bearer YOUR_JWT_TOKEN"
```

### Approve Adjustment
```bash
curl -X POST http://localhost:5050/api/adjustments/{id}/approve \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "comments": "Approved"
  }'
```

### Reject Adjustment
```bash
curl -X POST http://localhost:5050/api/adjustments/{id}/reject \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "reason": "Insufficient justification"
  }'
```

---

## Database Schema

### Table: `adjustment_requests`
```sql
CREATE TABLE adjustment_requests (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    rfa_number VARCHAR(50) NOT NULL UNIQUE,
    request_date TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    requested_by_id UUID NOT NULL REFERENCES users(id),
    department_id UUID NOT NULL REFERENCES departments(id),
    purpose VARCHAR(500) NOT NULL,
    details TEXT NOT NULL,
    amount_adjusted DECIMAL(15,2) NOT NULL,
    business_manager_id UUID REFERENCES users(id),
    status INTEGER NOT NULL DEFAULT 0, -- 0=PENDING, 1=APPROVED, 2=REJECTED
    approved_by_id UUID REFERENCES users(id),
    approved_date TIMESTAMPTZ,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

-- Indexes
CREATE UNIQUE INDEX ix_adjustment_requests_rfa_number ON adjustment_requests(rfa_number);
CREATE INDEX ix_adjustment_requests_status ON adjustment_requests(status);
CREATE INDEX ix_adjustment_requests_requested_by_id ON adjustment_requests(requested_by_id);
CREATE INDEX ix_adjustment_requests_business_manager_id ON adjustment_requests(business_manager_id);
CREATE INDEX ix_adjustment_requests_approved_by_id ON adjustment_requests(approved_by_id);
CREATE INDEX ix_adjustment_requests_department_id ON adjustment_requests(department_id);
```

---

## Files Created/Modified

### Backend Files Created:
1. `DocumentFlow.Domain/Enums/AdjustmentStatus.cs`
2. `DocumentFlow.Domain/Entities/AdjustmentRequest.cs`
3. `DocumentFlow.Infrastructure/Configurations/AdjustmentRequestConfiguration.cs`
4. `DocumentFlow.Infrastructure/Services/AdjustmentService.cs`
5. `DocumentFlow.Infrastructure/Migrations/20251117071144_AddAdjustmentRequests.cs`
6. `DocumentFlow.Application/DTOs/Adjustments/AdjustmentRequestDto.cs`
7. `DocumentFlow.Application/DTOs/Adjustments/CreateAdjustmentRequest.cs`
8. `DocumentFlow.Application/DTOs/Adjustments/ApproveRejectAdjustmentRequest.cs`
9. `DocumentFlow.Application/Interfaces/IAdjustmentService.cs`
10. `DocumentFlow.API/Controllers/AdjustmentsController.cs`

### Backend Files Modified:
1. `DocumentFlow.Infrastructure/Data/DocumentFlowDbContext.cs` - Added DbSet<AdjustmentRequest>
2. `DocumentFlow.API/Program.cs` - Registered IAdjustmentService

### Frontend Files Created:
1. `src/services/adjustmentService.ts`
2. `src/components/adjustments/AdjustmentList.tsx`
3. `src/components/adjustments/CreateAdjustment.tsx`
4. `src/components/adjustments/AdjustmentDetails.tsx`

### Frontend Files Modified:
1. `src/types/index.ts` - Added AdjustmentStatus type and AdjustmentRequest interface
2. `src/App.tsx` - Added adjustment routes and navigation
3. `src/components/layout/DashboardLayout.tsx` - Added navigation menu item

---

## Build Verification

### Backend Build
✅ **Status**: Successful
- dotnet build completed without errors
- Migration applied successfully to database
- All services registered in DI container

### Frontend Build
✅ **Status**: Successful
```
vite v5.4.8 building for production...
✓ 1549 modules transformed.
dist/index.html                   0.47 kB │ gzip:  0.30 kB
dist/assets/index-Xl0s5CU0.css   20.85 kB │ gzip:  4.36 kB
dist/assets/index-CXx1PGLG.js   292.59 kB │ gzip: 78.36 kB
✓ built in 1.26s
```

### Runtime Status
✅ **Backend**: Running on http://localhost:5050
✅ **Frontend**: Running on http://localhost:5173

---

## Next Steps (Phase 1 Continuation)

According to the implementation plan, the next items to implement are:

### Phase 1 - Days 4-5: Plane Ticket Request
- Backend: PlaneTicketRequest entity, service, controller
- Frontend: Components for ticket request creation and approval
- Features: Passenger details, trip type, departure/return info

### Phase 1 - Days 6-7: Material Issuance Slip
- Backend: MaterialIssuanceSlip entity with MaterialItem items
- Frontend: Material request form with project tracking
- Features: Warehouse integration, quantity tracking

### Phase 1 - Days 8-10: Personnel Request
- Backend: PersonnelRequest entity with hiring workflow
- Frontend: Job posting form, candidate tracking
- Features: Budget approval, HR review workflow

---

## Documentation References

- **Gap Analysis**: `MACTAN_ROCK_GAP_ANALYSIS_v1.0.3.md`
- **Implementation Plan**: `IMPLEMENTATION_PLAN_PHASED.md`
- **UEMF Model**: `/Users/marlonceniza/Documents/VS Code Projects/UEML/document-flow-model.ueml`
- **Backend Architecture**: `BACKEND_README.md`

---

## Admin Credentials
- **Email**: admin@df.com
- **Password**: 1Qaz2wsx

---

**Implementation completed by**: GitHub Copilot
**Date**: November 17, 2024
**Status**: ✅ Complete and tested
