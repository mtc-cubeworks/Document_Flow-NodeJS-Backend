namespace DocumentFlow.Domain.Enums;

public enum PersonnelRequestStatus
{
    DRAFT = 0,
    SUBMITTED = 1,
    HR_REVIEW = 2,
    PENDING_APPROVAL = 3,
    APPROVED = 4,
    REJECTED = 5,
    RECRUITING = 6,
    FILLED = 7,
    CANCELLED = 8
}
