-- Migration: Add Plane Ticket Requests
-- Created: 2025-11-17
-- Description: Creates plane_ticket_requests table for travel booking management

CREATE TABLE plane_ticket_requests (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    
    -- Passenger Information
    first_name VARCHAR(100) NOT NULL,
    middle_name VARCHAR(100),
    family_name VARCHAR(100) NOT NULL,
    contact_number VARCHAR(50) NOT NULL,
    
    -- Travel Details
    charge_to VARCHAR(200) NOT NULL,
    trip_type VARCHAR(50) NOT NULL,
    departure_date TIMESTAMP NOT NULL,
    departure_location VARCHAR(200) NOT NULL,
    return_date TIMESTAMP,
    return_location VARCHAR(200),
    baggage VARCHAR(100),
    purpose_of_travel TEXT NOT NULL,
    
    -- Workflow Fields
    request_number VARCHAR(50) NOT NULL UNIQUE,
    status VARCHAR(50) NOT NULL DEFAULT 'DRAFT',
    prepared_by_id UUID NOT NULL REFERENCES users(id) ON DELETE RESTRICT,
    approved_by_id UUID REFERENCES users(id) ON DELETE RESTRICT,
    approved_date TIMESTAMP,
    rejection_reason TEXT,
    
    -- Booking Details
    booking_reference VARCHAR(100),
    booking_date TIMESTAMP,
    airline VARCHAR(100),
    flight_number VARCHAR(50),
    ticket_cost DECIMAL(15,2),
    
    -- Additional Information
    notes TEXT,
    
    -- Timestamps
    created_at TIMESTAMP NOT NULL DEFAULT NOW(),
    updated_at TIMESTAMP,
    
    -- Constraints
    CONSTRAINT chk_trip_type CHECK (trip_type IN ('ONE_WAY', 'ROUND_TRIP')),
    CONSTRAINT chk_status CHECK (status IN ('DRAFT', 'SUBMITTED', 'APPROVED', 'REJECTED', 'BOOKED', 'CANCELLED')),
    CONSTRAINT chk_ticket_cost CHECK (ticket_cost IS NULL OR ticket_cost >= 0)
);

-- Create indexes
CREATE INDEX idx_plane_ticket_request_number ON plane_ticket_requests(request_number);
CREATE INDEX idx_plane_ticket_status ON plane_ticket_requests(status);
CREATE INDEX idx_plane_ticket_prepared_by ON plane_ticket_requests(prepared_by_id);
CREATE INDEX idx_plane_ticket_departure_date ON plane_ticket_requests(departure_date);

-- Add comment
COMMENT ON TABLE plane_ticket_requests IS 'Stores plane ticket requests for employee travel';
