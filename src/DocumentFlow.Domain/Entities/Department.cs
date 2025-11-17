using DocumentFlow.Domain.Common;
using DocumentFlow.Domain.Enums;

namespace DocumentFlow.Domain.Entities;

public class Department : BaseEntity
{
    public string DepartmentCode { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public DepartmentType DepartmentType { get; set; }
    public Guid? HeadOfDepartmentId { get; set; }
    public string CostCenter { get; set; } = string.Empty;
    public decimal BudgetLimit { get; set; }

    // Navigation properties
    public User? HeadOfDepartment { get; set; }
    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<RequisitionSlip> RequisitionSlips { get; set; } = new List<RequisitionSlip>();
    public ICollection<RequisitionForPayment> RequisitionsForPayment { get; set; } = new List<RequisitionForPayment>();
    public ICollection<OtherRequest> OtherRequests { get; set; } = new List<OtherRequest>();
    public ICollection<PersonnelRequest> PersonnelRequests { get; set; } = new List<PersonnelRequest>();
}
