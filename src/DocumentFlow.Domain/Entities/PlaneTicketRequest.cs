using DocumentFlow.Domain.Common;
using DocumentFlow.Domain.Enums;

namespace DocumentFlow.Domain.Entities;

public class PlaneTicketRequest : BaseEntity
{
    // Passenger Information
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string FamilyName { get; set; } = string.Empty;
    public string ContactNumber { get; set; } = string.Empty;
    
    // Travel Details
    public string ChargeTo { get; set; } = string.Empty;
    public TripType TripType { get; set; }
    public DateTime DepartureDate { get; set; }
    public string DepartureLocation { get; set; } = string.Empty;
    public DateTime? ReturnDate { get; set; }
    public string? ReturnLocation { get; set; }
    public string? Baggage { get; set; }
    public string PurposeOfTravel { get; set; } = string.Empty;
    
    // Workflow Fields
    public string RequestNumber { get; set; } = string.Empty;
    public PlaneTicketStatus Status { get; set; } = PlaneTicketStatus.DRAFT;
    public Guid PreparedById { get; set; }
    public User PreparedBy { get; set; } = null!;
    public Guid? ApprovedById { get; set; }
    public User? ApprovedBy { get; set; }
    public DateTime? ApprovedDate { get; set; }
    public string? RejectionReason { get; set; }
    
    // Booking Details
    public string? BookingReference { get; set; }
    public DateTime? BookingDate { get; set; }
    public string? Airline { get; set; }
    public string? FlightNumber { get; set; }
    public decimal? TicketCost { get; set; }
    
    // Additional Notes
    public string? Notes { get; set; }
}
