-- Migration: Add Cash Advance Agreements
-- Created: 2025-11-17
-- Description: Creates cash_advance_agreements table for employee cash advance management

CREATE TABLE cash_advance_agreements (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    
    -- Employee Information
    employee_id UUID NOT NULL REFERENCES users(id) ON DELETE RESTRICT,
    employee_name VARCHAR(200) NOT NULL,
    
    -- Agreement Details
    agreement_number VARCHAR(50) NOT NULL UNIQUE,
    cash_advance_amount DECIMAL(15,2) NOT NULL,
    repayment_amount DECIMAL(15,2) NOT NULL,
    repayment_terms TEXT,
    signed_date TIMESTAMP NOT NULL,
    
    -- Workflow Fields
    status VARCHAR(50) NOT NULL DEFAULT 'DRAFT',
    approved_by_id UUID REFERENCES users(id) ON DELETE RESTRICT,
    approved_date TIMESTAMP,
    rejection_reason TEXT,
    
    -- Disbursement Details
    disbursement_date TIMESTAMP,
    disbursement_method VARCHAR(100),
    disbursement_reference VARCHAR(100),
    
    -- Repayment Tracking
    amount_repaid DECIMAL(15,2),
    remaining_balance DECIMAL(15,2),
    completion_date TIMESTAMP,
    
    -- Additional Information
    purpose TEXT,
    notes TEXT,
    
    -- Timestamps
    created_at TIMESTAMP NOT NULL DEFAULT NOW(),
    updated_at TIMESTAMP,
    
    -- Constraints
    CONSTRAINT chk_status CHECK (status IN ('DRAFT', 'SUBMITTED', 'APPROVED', 'REJECTED', 'DISBURSED', 'REPAYING', 'COMPLETED', 'CANCELLED')),
    CONSTRAINT chk_cash_advance_amount CHECK (cash_advance_amount > 0),
    CONSTRAINT chk_repayment_amount CHECK (repayment_amount > 0),
    CONSTRAINT chk_amount_repaid CHECK (amount_repaid IS NULL OR amount_repaid >= 0),
    CONSTRAINT chk_remaining_balance CHECK (remaining_balance IS NULL OR remaining_balance >= 0)
);

-- Create indexes
CREATE INDEX idx_cash_advance_agreement_number ON cash_advance_agreements(agreement_number);
CREATE INDEX idx_cash_advance_status ON cash_advance_agreements(status);
CREATE INDEX idx_cash_advance_employee ON cash_advance_agreements(employee_id);
CREATE INDEX idx_cash_advance_signed_date ON cash_advance_agreements(signed_date);

-- Add comment
COMMENT ON TABLE cash_advance_agreements IS 'Stores employee cash advance agreements and repayment tracking';
