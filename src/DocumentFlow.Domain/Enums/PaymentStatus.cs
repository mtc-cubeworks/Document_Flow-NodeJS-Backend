namespace DocumentFlow.Domain.Enums;

public enum PaymentStatus
{
    DRAFT,
    SUBMITTED,
    PENDING_APPROVAL,
    APPROVED,
    REJECTED,
    CV_GENERATED,
    CHECK_ISSUED,
    DISBURSED,
    CANCELLED
}
