using DocumentFlow.Domain.Entities;
using DocumentFlow.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocumentFlow.Infrastructure.Data.Configurations;

public class PlaneTicketRequestConfiguration : IEntityTypeConfiguration<PlaneTicketRequest>
{
    public void Configure(EntityTypeBuilder<PlaneTicketRequest> builder)
    {
        builder.ToTable("plane_ticket_requests");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .HasColumnName("id");

        builder.Property(p => p.FirstName)
            .HasColumnName("first_name")
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.MiddleName)
            .HasColumnName("middle_name")
            .HasMaxLength(100);

        builder.Property(p => p.FamilyName)
            .HasColumnName("family_name")
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.ContactNumber)
            .HasColumnName("contact_number")
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.ChargeTo)
            .HasColumnName("charge_to")
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.TripType)
            .HasColumnName("trip_type")
            .IsRequired()
            .HasConversion<string>();

        builder.Property(p => p.DepartureDate)
            .HasColumnName("departure_date")
            .IsRequired();

        builder.Property(p => p.DepartureLocation)
            .HasColumnName("departure_location")
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.ReturnDate)
            .HasColumnName("return_date");

        builder.Property(p => p.ReturnLocation)
            .HasColumnName("return_location")
            .HasMaxLength(200);

        builder.Property(p => p.Baggage)
            .HasColumnName("baggage")
            .HasMaxLength(100);

        builder.Property(p => p.PurposeOfTravel)
            .HasColumnName("purpose_of_travel")
            .IsRequired();

        builder.Property(p => p.RequestNumber)
            .HasColumnName("request_number")
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.Status)
            .HasColumnName("status")
            .IsRequired()
            .HasConversion<string>();

        builder.Property(p => p.PreparedById)
            .HasColumnName("prepared_by_id")
            .IsRequired();

        builder.Property(p => p.ApprovedById)
            .HasColumnName("approved_by_id");

        builder.Property(p => p.ApprovedDate)
            .HasColumnName("approved_date");

        builder.Property(p => p.RejectionReason)
            .HasColumnName("rejection_reason");

        builder.Property(p => p.BookingReference)
            .HasColumnName("booking_reference")
            .HasMaxLength(100);

        builder.Property(p => p.BookingDate)
            .HasColumnName("booking_date");

        builder.Property(p => p.Airline)
            .HasColumnName("airline")
            .HasMaxLength(100);

        builder.Property(p => p.FlightNumber)
            .HasColumnName("flight_number")
            .HasMaxLength(50);

        builder.Property(p => p.TicketCost)
            .HasColumnName("ticket_cost")
            .HasColumnType("decimal(15,2)");

        builder.Property(p => p.Notes)
            .HasColumnName("notes");

        builder.Property(p => p.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(p => p.UpdatedAt)
            .HasColumnName("updated_at");

        // Relationships
        builder.HasOne(p => p.PreparedBy)
            .WithMany(u => u.PlaneTicketRequests)
            .HasForeignKey(p => p.PreparedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.ApprovedBy)
            .WithMany()
            .HasForeignKey(p => p.ApprovedById)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(p => p.RequestNumber)
            .IsUnique()
            .HasDatabaseName("idx_plane_ticket_request_number");

        builder.HasIndex(p => p.Status)
            .HasDatabaseName("idx_plane_ticket_status");

        builder.HasIndex(p => p.PreparedById)
            .HasDatabaseName("idx_plane_ticket_prepared_by");

        builder.HasIndex(p => p.DepartureDate)
            .HasDatabaseName("idx_plane_ticket_departure_date");
    }
}
