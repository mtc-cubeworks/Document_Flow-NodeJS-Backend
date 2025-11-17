using System.Text;
using DocumentFlow.API.Authorization;
using DocumentFlow.Application.Interfaces;
using DocumentFlow.Infrastructure.Data;
using DocumentFlow.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure PostgreSQL Database
builder.Services.AddDbContext<DocumentFlowDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure JWT Authentication
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["Secret"] ?? throw new InvalidOperationException("JWT Secret not configured");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
    };
});

// Configure Authorization with Permission Policies
builder.Services.AddAuthorization(options =>
{
    // Dynamically add permission-based policies
    var permissionType = typeof(DocumentFlow.Domain.Constants.Permissions);
    var permissionFields = permissionType.GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);

    foreach (var field in permissionFields)
    {
        if (field.FieldType == typeof(string))
        {
            var permissionValue = field.GetValue(null)?.ToString();
            if (!string.IsNullOrEmpty(permissionValue))
            {
                options.AddPolicy($"Permission:{permissionValue}", policy =>
                    policy.Requirements.Add(new PermissionRequirement(permissionValue)));
            }
        }
    }
});

// Register authorization handlers
builder.Services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();

// Register HttpContextAccessor for accessing current user context
builder.Services.AddHttpContextAccessor();

// Register application services
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IRequisitionService, RequisitionService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IDocumentService, DocumentService>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();
builder.Services.AddScoped<IBankAccountService, BankAccountService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAdjustmentService, AdjustmentService>();
builder.Services.AddScoped<IMaterialIssuanceService, MaterialIssuanceService>();
builder.Services.AddScoped<IPersonnelRequestService, PersonnelRequestService>();
builder.Services.AddScoped<IPlaneTicketRequestService, PlaneTicketRequestService>();
builder.Services.AddScoped<ICashAdvanceAgreementService, CashAdvanceAgreementService>();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:5174", "http://localhost:5175", "http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowFrontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
