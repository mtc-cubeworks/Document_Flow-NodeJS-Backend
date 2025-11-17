using DocumentFlow.Application.DTOs.PersonnelRequests;
using DocumentFlow.Application.DTOs.PlaneTickets;
using DocumentFlow.Application.Interfaces;
using DocumentFlow.Domain.Entities;
using DocumentFlow.Domain.Enums;
using DocumentFlow.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace DocumentFlow.Infrastructure.Services;

public class PlaneTicketRequestService : IPlaneTicketRequestService
{
    private readonly DocumentFlowDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public PlaneTicketRequestService(
        DocumentFlowDbContext context,
        IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.Parse(userIdClaim ?? throw new UnauthorizedAccessException("User not authenticated"));
    }

    public async Task<IEnumerable<PlaneTicketRequestDto>> GetAllAsync()
    {
        var requests = await _context.PlaneTicketRequests
            .Include(p => p.PreparedBy)
            .Include(p => p.ApprovedBy)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        return requests.Select(MapToDto);
    }

    public async Task<PlaneTicketRequestDto?> GetByIdAsync(Guid id)
    {
        var request = await _context.PlaneTicketRequests
            .Include(p => p.PreparedBy)
            .Include(p => p.ApprovedBy)
            .FirstOrDefaultAsync(p => p.Id == id);

        return request == null ? null : MapToDto(request);
    }

    public async Task<IEnumerable<PlaneTicketRequestDto>> GetPendingApprovalAsync()
    {
        var requests = await _context.PlaneTicketRequests
            .Include(p => p.PreparedBy)
            .Include(p => p.ApprovedBy)
            .Where(p => p.Status == PlaneTicketStatus.SUBMITTED)
            .OrderBy(p => p.DepartureDate)
            .ToListAsync();

        return requests.Select(MapToDto);
    }

    public async Task<IEnumerable<PlaneTicketRequestDto>> GetByPreparedByAsync(Guid preparedById)
    {
        var requests = await _context.PlaneTicketRequests
            .Include(p => p.PreparedBy)
            .Include(p => p.ApprovedBy)
            .Where(p => p.PreparedById == preparedById)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        return requests.Select(MapToDto);
    }

    public async Task<PlaneTicketRequestDto> CreateAsync(CreatePlaneTicketRequestRequest request)
    {
        var currentUserId = GetCurrentUserId();

        var planeTicketRequest = new PlaneTicketRequest
        {
            FirstName = request.FirstName,
            MiddleName = request.MiddleName,
            FamilyName = request.FamilyName,
            ContactNumber = request.ContactNumber,
            ChargeTo = request.ChargeTo,
            TripType = request.TripType,
            DepartureDate = request.DepartureDate,
            DepartureLocation = request.DepartureLocation,
            ReturnDate = request.ReturnDate,
            ReturnLocation = request.ReturnLocation,
            Baggage = request.Baggage,
            PurposeOfTravel = request.PurposeOfTravel,
            Notes = request.Notes,
            RequestNumber = $"PT-{DateTime.UtcNow:yyyyMMddHHmmss}",
            Status = PlaneTicketStatus.DRAFT,
            PreparedById = currentUserId,
            CreatedAt = DateTime.UtcNow
        };

        _context.PlaneTicketRequests.Add(planeTicketRequest);
        await _context.SaveChangesAsync();

        return (await GetByIdAsync(planeTicketRequest.Id))!;
    }

    public async Task<PlaneTicketRequestDto> UpdateAsync(Guid id, UpdatePlaneTicketRequestRequest request)
    {
        var currentUserId = GetCurrentUserId();
        var planeTicketRequest = await _context.PlaneTicketRequests.FindAsync(id);

        if (planeTicketRequest == null)
            throw new KeyNotFoundException($"Plane ticket request with ID {id} not found");

        if (planeTicketRequest.Status != PlaneTicketStatus.DRAFT)
            throw new InvalidOperationException("Can only update requests in DRAFT status");

        if (planeTicketRequest.PreparedById != currentUserId)
            throw new UnauthorizedAccessException("You can only update your own requests");

        if (request.FirstName != null) planeTicketRequest.FirstName = request.FirstName;
        if (request.MiddleName != null) planeTicketRequest.MiddleName = request.MiddleName;
        if (request.FamilyName != null) planeTicketRequest.FamilyName = request.FamilyName;
        if (request.ContactNumber != null) planeTicketRequest.ContactNumber = request.ContactNumber;
        if (request.ChargeTo != null) planeTicketRequest.ChargeTo = request.ChargeTo;
        if (request.TripType != null) planeTicketRequest.TripType = request.TripType.Value;
        if (request.DepartureDate != null) planeTicketRequest.DepartureDate = request.DepartureDate.Value;
        if (request.DepartureLocation != null) planeTicketRequest.DepartureLocation = request.DepartureLocation;
        if (request.ReturnDate != null) planeTicketRequest.ReturnDate = request.ReturnDate;
        if (request.ReturnLocation != null) planeTicketRequest.ReturnLocation = request.ReturnLocation;
        if (request.Baggage != null) planeTicketRequest.Baggage = request.Baggage;
        if (request.PurposeOfTravel != null) planeTicketRequest.PurposeOfTravel = request.PurposeOfTravel;
        if (request.Notes != null) planeTicketRequest.Notes = request.Notes;

        planeTicketRequest.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(id))!;
    }

    public async Task DeleteAsync(Guid id)
    {
        var currentUserId = GetCurrentUserId();
        var planeTicketRequest = await _context.PlaneTicketRequests.FindAsync(id);

        if (planeTicketRequest == null)
            throw new KeyNotFoundException($"Plane ticket request with ID {id} not found");

        if (planeTicketRequest.Status != PlaneTicketStatus.DRAFT)
            throw new InvalidOperationException("Can only delete requests in DRAFT status");

        if (planeTicketRequest.PreparedById != currentUserId)
            throw new UnauthorizedAccessException("You can only delete your own requests");

        _context.PlaneTicketRequests.Remove(planeTicketRequest);
        await _context.SaveChangesAsync();
    }

    public async Task<PlaneTicketRequestDto> SubmitAsync(Guid id)
    {
        var currentUserId = GetCurrentUserId();
        var planeTicketRequest = await _context.PlaneTicketRequests.FindAsync(id);

        if (planeTicketRequest == null)
            throw new KeyNotFoundException($"Plane ticket request with ID {id} not found");

        if (planeTicketRequest.Status != PlaneTicketStatus.DRAFT)
            throw new InvalidOperationException("Can only submit requests in DRAFT status");

        if (planeTicketRequest.PreparedById != currentUserId)
            throw new UnauthorizedAccessException("You can only submit your own requests");

        planeTicketRequest.Status = PlaneTicketStatus.SUBMITTED;
        planeTicketRequest.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(id))!;
    }

    public async Task<PlaneTicketRequestDto> ApproveAsync(Guid id, ApprovePlaneTicketRequestRequest request)
    {
        var currentUserId = GetCurrentUserId();
        var planeTicketRequest = await _context.PlaneTicketRequests.FindAsync(id);

        if (planeTicketRequest == null)
            throw new KeyNotFoundException($"Plane ticket request with ID {id} not found");

        if (planeTicketRequest.Status != PlaneTicketStatus.SUBMITTED)
            throw new InvalidOperationException("Can only approve requests in SUBMITTED status");

        planeTicketRequest.Status = PlaneTicketStatus.APPROVED;
        planeTicketRequest.ApprovedById = currentUserId;
        planeTicketRequest.ApprovedDate = DateTime.UtcNow;
        planeTicketRequest.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(id))!;
    }

    public async Task<PlaneTicketRequestDto> RejectAsync(Guid id, RejectPlaneTicketRequestRequest request)
    {
        var currentUserId = GetCurrentUserId();
        var planeTicketRequest = await _context.PlaneTicketRequests.FindAsync(id);

        if (planeTicketRequest == null)
            throw new KeyNotFoundException($"Plane ticket request with ID {id} not found");

        if (planeTicketRequest.Status != PlaneTicketStatus.SUBMITTED)
            throw new InvalidOperationException("Can only reject requests in SUBMITTED status");

        planeTicketRequest.Status = PlaneTicketStatus.REJECTED;
        planeTicketRequest.RejectionReason = request.Reason;
        planeTicketRequest.ApprovedById = currentUserId;
        planeTicketRequest.ApprovedDate = DateTime.UtcNow;
        planeTicketRequest.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(id))!;
    }

    public async Task<PlaneTicketRequestDto> MarkAsBookedAsync(Guid id, BookPlaneTicketRequest request)
    {
        var planeTicketRequest = await _context.PlaneTicketRequests.FindAsync(id);

        if (planeTicketRequest == null)
            throw new KeyNotFoundException($"Plane ticket request with ID {id} not found");

        if (planeTicketRequest.Status != PlaneTicketStatus.APPROVED)
            throw new InvalidOperationException("Can only mark requests as booked when they are approved");

        planeTicketRequest.Status = PlaneTicketStatus.BOOKED;
        planeTicketRequest.BookingReference = request.BookingReference;
        planeTicketRequest.BookingDate = request.BookingDate;
        planeTicketRequest.Airline = request.Airline;
        planeTicketRequest.FlightNumber = request.FlightNumber;
        planeTicketRequest.TicketCost = request.TicketCost;
        planeTicketRequest.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(id))!;
    }

    public async Task<PlaneTicketRequestDto> CancelAsync(Guid id, string reason)
    {
        var planeTicketRequest = await _context.PlaneTicketRequests.FindAsync(id);

        if (planeTicketRequest == null)
            throw new KeyNotFoundException($"Plane ticket request with ID {id} not found");

        if (planeTicketRequest.Status == PlaneTicketStatus.CANCELLED)
            throw new InvalidOperationException("Request is already cancelled");

        planeTicketRequest.Status = PlaneTicketStatus.CANCELLED;
        planeTicketRequest.RejectionReason = reason;
        planeTicketRequest.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(id))!;
    }

    private PlaneTicketRequestDto MapToDto(PlaneTicketRequest request)
    {
        return new PlaneTicketRequestDto
        {
            Id = request.Id,
            FirstName = request.FirstName,
            MiddleName = request.MiddleName,
            FamilyName = request.FamilyName,
            ContactNumber = request.ContactNumber,
            ChargeTo = request.ChargeTo,
            TripType = request.TripType,
            DepartureDate = request.DepartureDate,
            DepartureLocation = request.DepartureLocation,
            ReturnDate = request.ReturnDate,
            ReturnLocation = request.ReturnLocation,
            Baggage = request.Baggage,
            PurposeOfTravel = request.PurposeOfTravel,
            RequestNumber = request.RequestNumber,
            Status = request.Status,
            PreparedById = request.PreparedById,
            PreparedBy = request.PreparedBy != null ? new UserSummaryDto
            {
                Id = request.PreparedBy.Id,
                EmployeeId = request.PreparedBy.EmployeeId,
                FirstName = request.PreparedBy.FirstName,
                LastName = request.PreparedBy.LastName,
                Email = request.PreparedBy.Email
            } : null,
            ApprovedById = request.ApprovedById,
            ApprovedBy = request.ApprovedBy != null ? new UserSummaryDto
            {
                Id = request.ApprovedBy.Id,
                EmployeeId = request.ApprovedBy.EmployeeId,
                FirstName = request.ApprovedBy.FirstName,
                LastName = request.ApprovedBy.LastName,
                Email = request.ApprovedBy.Email
            } : null,
            ApprovedDate = request.ApprovedDate,
            RejectionReason = request.RejectionReason,
            BookingReference = request.BookingReference,
            BookingDate = request.BookingDate,
            Airline = request.Airline,
            FlightNumber = request.FlightNumber,
            TicketCost = request.TicketCost,
            Notes = request.Notes,
            CreatedAt = request.CreatedAt,
            UpdatedAt = request.UpdatedAt
        };
    }
}
