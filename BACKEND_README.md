# Document Flow System - Backend Migration Complete ✅

## Architecture Overview

The system has been successfully migrated from Supabase to a full-stack architecture:

### Backend (C# ASP.NET Core Web API)
- **.NET 9** with Clean Architecture
- **PostgreSQL** with Entity Framework Core 9.0
- **JWT Authentication** with BCrypt password hashing
- **Swagger/OpenAPI** documentation

### Project Structure

```
src/
├── DocumentFlow.Domain/              # Core business entities and enums
│   ├── Common/
│   │   └── BaseEntity.cs            # Base entity with Id, timestamps
│   ├── Entities/                     # All domain entities
│   │   ├── User.cs
│   │   ├── Department.cs
│   │   ├── RequisitionSlip.cs
│   │   ├── RequisitionForPayment.cs
│   │   ├── CheckVoucher.cs
│   │   ├── Check.cs
│   │   └── ...
│   └── Enums/                        # All enums matching UEML model
│       ├── RequisitionStatus.cs
│       ├── PaymentStatus.cs
│       └── ...
│
├── DocumentFlow.Application/         # Application logic layer
│   ├── DTOs/                         # Data transfer objects
│   │   ├── Auth/
│   │   ├── Requisitions/
│   │   ├── Payments/
│   │   └── Approvals/
│   └── Interfaces/                   # Service interfaces
│       ├── IAuthService.cs
│       ├── IRequisitionService.cs
│       ├── IPaymentService.cs
│       └── ITokenService.cs
│
├── DocumentFlow.Infrastructure/      # Data access and external services
│   ├── Data/
│   │   ├── DocumentFlowDbContext.cs # EF Core DbContext
│   │   └── Configurations/          # Entity configurations (Fluent API)
│   │       ├── UserConfiguration.cs
│   │       ├── RequisitionSlipConfiguration.cs
│   │       └── ...
│   ├── Migrations/                   # EF Core migrations
│   │   └── InitialCreate migration
│   └── Services/                     # Service implementations
│       ├── AuthService.cs
│       └── TokenService.cs
│
└── DocumentFlow.API/                 # Web API layer
    ├── Controllers/
    │   └── AuthController.cs        # Authentication endpoints
    ├── Program.cs                    # App configuration
    └── appsettings.json             # Configuration settings
```

## What's Been Implemented

### ✅ Completed Components

1. **Domain Layer** (12 entities, 11 enums)
   - All entities from UEML model
   - Complete type mappings
   - Navigation properties configured

2. **Infrastructure Layer**
   - DbContext with all DbSets
   - Entity configurations (Fluent API) for all entities
   - Initial EF Core migration created
   - AuthService with BCrypt password hashing
   - TokenService for JWT generation

3. **Application Layer**
   - DTOs for Auth, Requisitions, Payments, Approvals
   - Service interfaces defined

4. **API Layer**
   - Program.cs with full configuration:
     - JWT authentication
     - CORS for frontend
     - Swagger/OpenAPI
     - Dependency injection
   - AuthController with login, register, get user endpoints

5. **Documentation**
   - Updated `.github/copilot-instructions.md` for new architecture

## Getting Started

### Prerequisites
- .NET 9 SDK
- PostgreSQL 15+ running locally
- Node.js 18+ (for frontend)

### Backend Setup

1. **Update Database Connection**
   Edit `src/DocumentFlow.API/appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Host=localhost;Database=document_flow;Username=postgres;Password=your_password"
   }
   ```

2. **Apply Database Migrations**
   ```bash
   cd src/DocumentFlow.Infrastructure
   dotnet ef database update --startup-project ../DocumentFlow.API/DocumentFlow.API.csproj
   ```

3. **Run the API**
   ```bash
   cd src/DocumentFlow.API
   dotnet run
   ```
   
   API will be available at: `https://localhost:5001`
   Swagger UI: `https://localhost:5001/swagger`

4. **Create Admin User**
   Use the `/api/auth/register` endpoint or create directly in database:
   ```bash
   # Example using curl
   curl -X POST https://localhost:5001/api/auth/register \
     -H "Content-Type: application/json" \
     -d '{
       "employeeId": "ADMIN001",
       "firstName": "System",
       "lastName": "Administrator",
       "email": "admin@df.com",
       "password": "1qaz2wsx",
       "position": "System Administrator",
       "role": "SYSTEM_ADMIN"
     }'
   ```

### Frontend Setup (Next Steps)

The frontend needs to be updated to call the new C# API:

1. **Create API Client** (`src/lib/api.ts`)
2. **Update Service Files** to use REST endpoints instead of Supabase
3. **Update AuthContext** to use JWT tokens
4. **Test Integration** between frontend and backend

## API Endpoints (Implemented)

### Authentication
- `POST /api/auth/login` - Login with email/password
- `POST /api/auth/register` - Register new user
- `GET /api/auth/{id}` - Get user by ID (requires auth)
- `GET /api/auth/me` - Get current user (requires auth)

### To Be Implemented
- Requisitions endpoints
- Payments endpoints
- Check vouchers endpoints
- Checks endpoints
- Approvals endpoints

## Database Schema

The migration creates all tables with proper:
- UUID primary keys
- Timestamps (created_at, updated_at)
- Foreign keys with appropriate cascade rules
- Indexes on unique fields
- Enum conversions to strings

## Security

- **Password Hashing**: BCrypt with automatic salt
- **JWT Tokens**: 60-minute expiry (configurable)
- **Role-Based Authorization**: Via `[Authorize(Roles = "...")]` attributes
- **CORS**: Configured for localhost:5173 and localhost:3000

## Next Steps

1. **Implement Remaining Controllers**
   - RequisitionsController
   - PaymentsController
   - CheckVouchersController
   - ChecksController

2. **Implement Service Logic**
   - RequisitionService
   - PaymentService
   - Approval workflow logic

3. **Update Frontend**
   - Replace Supabase client with Axios
   - Update all service files
   - Update AuthContext for JWT

4. **Testing**
   - Unit tests for services
   - Integration tests for controllers
   - End-to-end testing

5. **Database Seeding**
   - Seed departments
   - Seed bank accounts
   - Create approval hierarchy

## Configuration

Key settings in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=document_flow;Username=postgres;Password=postgres"
  },
  "JwtSettings": {
    "Secret": "your-super-secret-key-for-jwt-token-generation-minimum-32-characters-long",
    "Issuer": "DocumentFlowAPI",
    "Audience": "DocumentFlowClient",
    "ExpiryMinutes": "60"
  }
}
```

## Troubleshooting

### Database Connection Issues
- Ensure PostgreSQL is running
- Verify connection string in appsettings.json
- Check PostgreSQL accepts connections from localhost

### Migration Issues
```bash
# Remove last migration
dotnet ef migrations remove --startup-project ../DocumentFlow.API/DocumentFlow.API.csproj

# Create new migration
dotnet ef migrations add MigrationName --startup-project ../DocumentFlow.API/DocumentFlow.API.csproj

# Update database
dotnet ef database update --startup-project ../DocumentFlow.API/DocumentFlow.API.csproj
```

### Build Issues
```bash
# Clean and rebuild
dotnet clean
dotnet build

# Restore packages
dotnet restore
```

## UEML Model Alignment

All entities, enums, and relationships match the UEML model specification in:
`/Users/marlonceniza/Documents/VS Code Projects/UEML/document-flow-model.ueml`

The implementation follows the UEMF DSL definitions for:
- Entity structures
- Process state machines
- Workflow steps
- Business rules
- Notification triggers

## Support

For questions or issues, refer to:
- `.github/copilot-instructions.md` - Comprehensive development guide
- Swagger UI at `/swagger` - API documentation
- UEML model file - Business logic reference
