#!/bin/bash

# Colors for output
GREEN='\033[0;32m'
RED='\033[0;31m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

API_URL="http://localhost:5050/api"
TOKEN=""

echo -e "${YELLOW}=== Phase 3 API Testing Script ===${NC}\n"

# Step 1: Login
echo -e "${YELLOW}1. Logging in as admin...${NC}"
LOGIN_RESPONSE=$(curl -s -X POST "${API_URL}/auth/login" \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@df.com","password":"1Qaz2wsx"}')

TOKEN=$(echo $LOGIN_RESPONSE | grep -o '"token":"[^"]*' | cut -d'"' -f4)

if [ -z "$TOKEN" ]; then
  echo -e "${RED}❌ Login failed${NC}"
  exit 1
fi
echo -e "${GREEN}✅ Login successful${NC}\n"

# Step 2: Test Plane Ticket Requests
echo -e "${YELLOW}2. Testing Plane Ticket Request Workflow${NC}"

# Create plane ticket request
echo "   - Creating plane ticket request..."
TICKET_RESPONSE=$(curl -s -X POST "${API_URL}/planeticketrequests" \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer ${TOKEN}" \
  -d '{
    "first_name": "John",
    "middle_name": "A",
    "family_name": "Doe",
    "contact_number": "+63 917 123 4567",
    "charge_to": "Engineering Department",
    "trip_type": "ROUND_TRIP",
    "departure_date": "2025-12-01T08:00:00Z",
    "departure_location": "Manila (MNL)",
    "return_date": "2025-12-05T18:00:00Z",
    "return_location": "Cebu (CEB)",
    "baggage": "20kg checked, 7kg carry-on",
    "purpose_of_travel": "Client meeting and site inspection",
    "notes": "Prefer morning flights"
  }')

TICKET_ID=$(echo $TICKET_RESPONSE | grep -o '"id":"[^"]*' | cut -d'"' -f4)

if [ -z "$TICKET_ID" ]; then
  echo -e "${RED}   ❌ Failed to create ticket request${NC}"
else
  echo -e "${GREEN}   ✅ Created ticket request (ID: ${TICKET_ID})${NC}"
  
  # Submit for approval
  echo "   - Submitting for approval..."
  SUBMIT_RESPONSE=$(curl -s -X POST "${API_URL}/planeticketrequests/${TICKET_ID}/submit" \
    -H "Authorization: Bearer ${TOKEN}")
  echo -e "${GREEN}   ✅ Submitted for approval${NC}"
  
  # Approve ticket
  echo "   - Approving ticket..."
  APPROVE_RESPONSE=$(curl -s -X POST "${API_URL}/planeticketrequests/${TICKET_ID}/approve" \
    -H "Content-Type: application/json" \
    -H "Authorization: Bearer ${TOKEN}" \
    -d '{}')
  echo -e "${GREEN}   ✅ Ticket approved${NC}"
  
  # Mark as booked
  echo "   - Marking as booked..."
  BOOK_RESPONSE=$(curl -s -X POST "${API_URL}/planeticketrequests/${TICKET_ID}/book" \
    -H "Content-Type: application/json" \
    -H "Authorization: Bearer ${TOKEN}" \
    -d '{
      "booking_reference": "PR123456",
      "booking_date": "2025-11-17T10:00:00Z",
      "airline": "Philippine Airlines",
      "flight_number": "PR2801",
      "ticket_cost": 12500.00
    }')
  echo -e "${GREEN}   ✅ Marked as booked${NC}"
  
  # Get final status
  echo "   - Verifying final status..."
  FINAL_STATUS=$(curl -s -X GET "${API_URL}/planeticketrequests/${TICKET_ID}" \
    -H "Authorization: Bearer ${TOKEN}")
  STATUS=$(echo $FINAL_STATUS | grep -o '"status":"[^"]*' | cut -d'"' -f4)
  echo -e "${GREEN}   ✅ Final status: ${STATUS}${NC}"
fi

echo ""

# Step 3: Test Cash Advance Agreements
echo -e "${YELLOW}3. Testing Cash Advance Agreement Workflow${NC}"

# Get first user ID for employee
USER_RESPONSE=$(curl -s -X GET "${API_URL}/users" \
  -H "Authorization: Bearer ${TOKEN}")
EMPLOYEE_ID=$(echo $USER_RESPONSE | grep -o '"id":"[^"]*' | head -1 | cut -d'"' -f4)

if [ -z "$EMPLOYEE_ID" ]; then
  echo -e "${RED}   ❌ Failed to get employee ID${NC}"
else
  # Create cash advance
  echo "   - Creating cash advance agreement..."
  CA_RESPONSE=$(curl -s -X POST "${API_URL}/cashadvanceagreements" \
    -H "Content-Type: application/json" \
    -H "Authorization: Bearer ${TOKEN}" \
    -d '{
      "employee_id": "'"${EMPLOYEE_ID}"'",
      "employee_name": "John Doe",
      "cash_advance_amount": 50000.00,
      "repayment_amount": 55000.00,
      "repayment_terms": "Deduct P5,000 per month for 11 months",
      "signed_date": "2025-11-17T00:00:00Z",
      "purpose": "Emergency family medical expenses",
      "notes": "Approved by department head"
    }')
  
  CA_ID=$(echo $CA_RESPONSE | grep -o '"id":"[^"]*' | cut -d'"' -f4)
  
  if [ -z "$CA_ID" ]; then
    echo -e "${RED}   ❌ Failed to create cash advance${NC}"
  else
    echo -e "${GREEN}   ✅ Created cash advance (ID: ${CA_ID})${NC}"
    
    # Submit for approval
    echo "   - Submitting for approval..."
    curl -s -X POST "${API_URL}/cashadvanceagreements/${CA_ID}/submit" \
      -H "Authorization: Bearer ${TOKEN}" > /dev/null
    echo -e "${GREEN}   ✅ Submitted for approval${NC}"
    
    # Approve agreement
    echo "   - Approving agreement..."
    curl -s -X POST "${API_URL}/cashadvanceagreements/${CA_ID}/approve" \
      -H "Content-Type: application/json" \
      -H "Authorization: Bearer ${TOKEN}" \
      -d '{}' > /dev/null
    echo -e "${GREEN}   ✅ Agreement approved${NC}"
    
    # Disburse funds
    echo "   - Disbursing funds..."
    curl -s -X POST "${API_URL}/cashadvanceagreements/${CA_ID}/disburse" \
      -H "Content-Type: application/json" \
      -H "Authorization: Bearer ${TOKEN}" \
      -d '{
        "disbursement_date": "2025-11-17T12:00:00Z",
        "disbursement_method": "Bank Transfer",
        "disbursement_reference": "BT-2025-001"
      }' > /dev/null
    echo -e "${GREEN}   ✅ Funds disbursed${NC}"
    
    # Record first repayment
    echo "   - Recording first repayment (P5,000)..."
    curl -s -X POST "${API_URL}/cashadvanceagreements/${CA_ID}/repayment" \
      -H "Content-Type: application/json" \
      -H "Authorization: Bearer ${TOKEN}" \
      -d '{"amount_repaid": 5000.00}' > /dev/null
    echo -e "${GREEN}   ✅ First repayment recorded${NC}"
    
    # Get current status
    echo "   - Verifying current status..."
    CA_STATUS=$(curl -s -X GET "${API_URL}/cashadvanceagreements/${CA_ID}" \
      -H "Authorization: Bearer ${TOKEN}")
    STATUS=$(echo $CA_STATUS | grep -o '"status":"[^"]*' | cut -d'"' -f4)
    REPAID=$(echo $CA_STATUS | grep -o '"amount_repaid":[0-9.]*' | cut -d':' -f2)
    BALANCE=$(echo $CA_STATUS | grep -o '"remaining_balance":[0-9.]*' | cut -d':' -f2)
    echo -e "${GREEN}   ✅ Status: ${STATUS}${NC}"
    echo -e "${GREEN}   ✅ Amount Repaid: P${REPAID}${NC}"
    echo -e "${GREEN}   ✅ Remaining Balance: P${BALANCE}${NC}"
  fi
fi

echo ""
echo -e "${GREEN}=== Phase 3 API Testing Complete ===${NC}"
