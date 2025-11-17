using DocumentFlow.Application.DTOs.PersonnelRequests;
using DocumentFlow.Domain.Enums;

namespace DocumentFlow.Application.DTOs.PlaneTickets;

public class PlaneTicketRequestDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string FamilyName { get; set; } = string.Empty;
    public string ContactNumber { get; set; } = string.Empty;
    public string ChargeTo { get; set; } = string.Empty;
    public TripType TripType { get; set; }
    public DateTime DepartureDate { get; set; }
    public string DepartureLocation { get; set; } = string.Empty;
    public DateTime? ReturnDate { get; set; }
    public string? ReturnLocation { get; set; }
    public string? Baggage { get; set; }
    public string PurposeOfTravel { get; set; } = string.Empty;
    public string RequestNumber { get; set; } = string.Empty;
    public PlaneTicketStatus Status { get; set; }
    public Guid PreparedById { get; set; }
    public UserSummaryDto? PreparedBy { get; set; }
    public Guid? ApprovedById { get; set; }
    public UserSummaryDto? ApprovedBy { get; set; }
    public DateTime? ApprovedDate { get; set; }
    public string? RejectionReason { get; set; }
    public string? BookingReference { get; set; }
    public DateTime? BookingDate { get; set; }
    public string? Airline { get; set; }
    public string? FlightNumber { get; set; }
    public decimal? TicketCost { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class CreatePlaneTicketRequestRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string FamilyName { get; set; } = string.Empty;
    public string ContactNumber { get; set; } = string.Empty;
    public string ChargeTo { get; set; } = string.Empty;
    public TripType TripType { get; set; }
    public DateTime DepartureDate { get; set; }
    public string DepartureLocation { get; set; } = string.Empty;
    public DateTime? ReturnDate { get; set; }
    public string? ReturnLocation { get; set; }
    public string? Baggage { get; set; }
    public string PurposeOfTravel { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

public class UpdatePlaneTicketRequestRequest
{
    public string? FirstName { get; set; }
    public string? MiddleName { get; set; }
    public string? FamilyName { get; set; }
    public string? ContactNumber { get; set; }
    public string? ChargeTo { get; set; }
    public TripType? TripType { get; set; }
    public DateTime? DepartureDate { get; set; }
    public string? DepartureLocation { get; set; }
    public DateTime? ReturnDate { get; set; }
    public string? ReturnLocation { get; set; }
    public string? Baggage { get; set; }
    public string? PurposeOfTravel { get; set; }
    public string? Notes { get; set; }
}

public class ApprovePlaneTicketRequestRequest
{
    public string? Comments { get; set; }
}

public class RejectPlaneTicketRequestRequest
{
    public string Reason { get; set; } = string.Empty;
}

public class BookPlaneTicketRequest
{
    public string BookingReference { get; set; } = string.Empty;
    public DateTime BookingDate { get; set; }
    public string? Airline { get; set; }
    public string? FlightNumber { get; set; }
    public decimal? TicketCost { get; set; }
}
