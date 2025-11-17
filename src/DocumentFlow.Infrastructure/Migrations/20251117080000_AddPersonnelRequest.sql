-- Migration: Add PersonnelRequest table
-- Generated: 2025-11-17
-- Description: Create personnel_requests table for HR staffing requests

CREATE TABLE personnel_requests (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    request_number VARCHAR(50) NOT NULL UNIQUE,
    request_date TIMESTAMPTZ NOT NULL DEFAULT CURRENT_DATE,
    requested_by_id UUID NOT NULL REFERENCES users(id),
    department_id UUID NOT NULL REFERENCES departments(id),
    
    -- Position Details
    position_title VARCHAR(200) NOT NULL,
    number_of_positions INTEGER NOT NULL DEFAULT 1,
    employment_type VARCHAR(50) NOT NULL,
    salary_range VARCHAR(50),
    
    -- Job Requirements
    educational_requirement TEXT NOT NULL,
    experience_required TEXT NOT NULL,
    skills_required TEXT NOT NULL, -- JSON array
    
    -- Job Description
    job_purpose TEXT NOT NULL,
    key_responsibilities TEXT NOT NULL, -- JSON array
    reporting_to VARCHAR(200),
    
    -- Justification
    reason_for_request TEXT NOT NULL,
    urgency VARCHAR(20) NOT NULL,
    expected_start_date TIMESTAMPTZ,
    
    -- Budget
    budget_approved BOOLEAN NOT NULL DEFAULT FALSE,
    budget_code VARCHAR(50),
    annual_cost DECIMAL(15,2),
    
    -- Approvals
    reviewed_by_id UUID REFERENCES users(id),
    reviewed_date TIMESTAMPTZ,
    approved_by_id UUID REFERENCES users(id),
    approved_date TIMESTAMPTZ,
    rejection_reason TEXT,
    
    status VARCHAR(50) NOT NULL DEFAULT 'DRAFT',
    current_approval_level INTEGER NOT NULL DEFAULT 0,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    
    CONSTRAINT chk_personnel_status CHECK (status IN ('DRAFT', 'SUBMITTED', 'HR_REVIEW', 'PENDING_APPROVAL', 'APPROVED', 'REJECTED', 'RECRUITING', 'FILLED', 'CANCELLED')),
    CONSTRAINT chk_employment_type CHECK (employment_type IN ('REGULAR', 'CONTRACTUAL', 'PART_TIME', 'PROJECT_BASED', 'TEMPORARY', 'PROBATIONARY')),
    CONSTRAINT chk_salary_range CHECK (salary_range IS NULL OR salary_range IN ('ENTRY_LEVEL', 'JUNIOR', 'MID_LEVEL', 'SENIOR', 'MANAGERIAL', 'EXECUTIVE')),
    CONSTRAINT chk_urgency CHECK (urgency IN ('LOW', 'MEDIUM', 'HIGH', 'IMMEDIATE'))
);

-- Create indexes for better query performance
CREATE INDEX ix_personnel_requests_request_number ON personnel_requests(request_number);
CREATE INDEX ix_personnel_requests_status ON personnel_requests(status);
CREATE INDEX ix_personnel_requests_department_id ON personnel_requests(department_id);
CREATE INDEX ix_personnel_requests_requested_by_id ON personnel_requests(requested_by_id);
CREATE INDEX ix_personnel_requests_request_date ON personnel_requests(request_date);
CREATE INDEX ix_personnel_requests_position_title ON personnel_requests(position_title);
