using DocumentFlow.Domain.Common;
using DocumentFlow.Domain.Enums;

namespace DocumentFlow.Domain.Entities;

public class User : BaseEntity
{
    public string EmployeeId { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public Guid? DepartmentId { get; set; }
    public string Position { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool IsActive { get; set; }

    // Navigation properties
    public Department? Department { get; set; }
    public ICollection<Approver> Approvers { get; set; } = new List<Approver>();
    public ICollection<RequisitionSlip> RequisitionSlips { get; set; } = new List<RequisitionSlip>();
    public ICollection<RequisitionForPayment> RequisitionsForPayment { get; set; } = new List<RequisitionForPayment>();
    public ICollection<ApprovalRecord> ApprovalRecords { get; set; } = new List<ApprovalRecord>();
    public ICollection<OtherRequest> OtherRequests { get; set; } = new List<OtherRequest>();
    public ICollection<PersonnelRequest> PersonnelRequests { get; set; } = new List<PersonnelRequest>();
    public ICollection<PlaneTicketRequest> PlaneTicketRequests { get; set; } = new List<PlaneTicketRequest>();
    public ICollection<CashAdvanceAgreement> CashAdvanceAgreements { get; set; } = new List<CashAdvanceAgreement>();
}
