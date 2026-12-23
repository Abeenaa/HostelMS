# Hostel Management System - Testing Checklist

This checklist covers all 20 user stories from the Mini SRS. Each story should be tested against its acceptance criteria before the final demo.

## Testing Status Legend
- ⬜ Not Started
- 🔄 In Progress  
- ✅ Passed
- ❌ Failed

---

## Authentication & Security

### US-01: User Login
**Status:** ⬜

**Test Cases:**
- [ ] Given valid credentials, when I submit the login form, then I am taken to the dashboard for my role
- [ ] Given wrong credentials, when I submit, then the system shows an error and does not log me in
- [ ] Given I am logged in as a Student, when I open an Administrator page URL, then access is denied

**Tested By:** ____________  
**Date:** ____________

---

### US-19: Change Password
**Status:** ⬜

**Test Cases:**
- [ ] Given my correct current password and a new password of at least 8 characters, when I submit, then the password is updated and stored hashed
- [ ] Given an incorrect current password, when I submit, then the system rejects the change and shows a message
- [ ] Given a new password and confirmation that do not match, when I submit, then a validation error is shown

**Tested By:** ____________  
**Date:** ____________

---

## Administrator Functions

### US-02: User Account Management
**Status:** ⬜

**Test Cases:**
- [ ] Given valid details, when I save a new account, then it is created with a hashed password and the chosen role
- [ ] Given a username that already exists, when I save, then the system rejects it with a message
- [ ] Given a deactivated account, when its owner tries to log in, then login is refused

**Tested By:** ____________  
**Date:** ____________

---

### US-03: Hostel and Block Management
**Status:** ⬜

**Test Cases:**
- [ ] Given a hostel name and block details, when I save, then the block appears in the block list
- [ ] Given a block name already used in the same hostel, when I save, then the system rejects it

**Tested By:** ____________  
**Date:** ____________

---

### US-04: Room Management
**Status:** ⬜

**Test Cases:**
- [ ] Given a block, room number, type and capacity greater than zero, when I save, then the room is created with status Available
- [ ] Given a room number that already exists in the block, when I save, then the system rejects it
- [ ] Given a capacity of zero or less, when I save, then a validation error is shown

**Tested By:** ____________  
**Date:** ____________

---

### US-05: Room Maintenance Status
**Status:** ⬜

**Test Cases:**
- [ ] Given a room marked Under Maintenance, when a Warden searches for rooms to allocate, then that room is not offered
- [ ] Given a room with current residents, when I try to mark it Under Maintenance, then the system warns me and requires the residents to be moved first

**Tested By:** ____________  
**Date:** ____________

---

### US-07: Application Approval/Rejection
**Status:** ⬜

**Test Cases:**
- [ ] Given a Pending application, when I approve it, then its status becomes Approved
- [ ] Given a Pending application, when I reject it without a reason, then the system requires a reason
- [ ] Given a decided application, when the Student logs in, then the decision is visible

**Tested By:** ____________  
**Date:** ____________

---

### US-11: Fee Rate Management
**Status:** ⬜

**Test Cases:**
- [ ] Given a room type and an amount greater than zero, when I save, then the fee is stored
- [ ] Given a negative or zero amount, when I save, then a validation error is shown

**Tested By:** ____________  
**Date:** ____________

---

### US-18: Search and Reports
**Status:** ⬜

**Test Cases:**
- [ ] Given a student name or ID, when I search, then matching records are listed
- [ ] Given the occupancy report, when I open it, then each block shows total capacity, occupied beds and available beds
- [ ] Given a date range, when I run the payment report, then total collected and outstanding amounts are shown

**Tested By:** ____________  
**Date:** ____________

---

## Warden Functions

### US-08: Room Allocation
**Status:** ⬜

**Test Cases:**
- [ ] Given an Approved student and a room with free capacity, when I allocate, then the allocation is saved and the room's occupied count increases by one
- [ ] Given a room that is full, when I try to allocate, then the system refuses and shows a message
- [ ] Given a student who is not Approved, when I try to allocate, then the system refuses

**Tested By:** ____________  
**Date:** ____________

---

### US-09: Check-In and Check-Out
**Status:** ⬜

**Test Cases:**
- [ ] Given an allocated student, when I record check-in, then the check-in date is saved and status becomes Checked-In
- [ ] Given a Checked-In student with zero balance, when I record check-out, then the room capacity is freed
- [ ] Given an outstanding balance, when I try to check out, then the system warns me before continuing

**Tested By:** ____________  
**Date:** ____________

---

### US-10: Room Transfer
**Status:** ⬜

**Test Cases:**
- [ ] Given a target room with free capacity, when I confirm the transfer, then the old room is freed and the new room is occupied
- [ ] Given a full target room, when I confirm, then the system refuses

**Tested By:** ____________  
**Date:** ____________

---

### US-12: Payment Recording
**Status:** ⬜

**Test Cases:**
- [ ] Given a resident and a valid amount, when I save, then a payment with a unique receipt number is created
- [ ] Given a payment, when it is saved, then the resident's balance is reduced by that amount
- [ ] Given an amount greater than the outstanding balance, when I save, then the system rejects it

**Tested By:** ____________  
**Date:** ____________

---

### US-15: Maintenance Request Status Update
**Status:** ⬜

**Test Cases:**
- [ ] Given a Pending request, when I set it to In Progress or Resolved, then the new status and date are saved
- [ ] Given a Resolved request, when the Student views it, then the Resolved status is shown

**Tested By:** ____________  
**Date:** ____________

---

### US-16: Visitor Logging
**Status:** ⬜

**Test Cases:**
- [ ] Given a resident and visitor name, when I record entry, then the entry time is saved
- [ ] Given an open visit, when I record exit, then the exit time is saved
- [ ] Given an exit time earlier than the entry time, when I save, then the system rejects it

**Tested By:** ____________  
**Date:** ____________

---

### US-20: Automatic Fee Charging at Check-In
**Status:** ⬜

**Test Cases:**
- [ ] Given a room type with a defined fee, when I record check-in, then a charge equal to that fee is added to the resident's balance
- [ ] Given a room type with no defined fee, when I record check-in, then the system warns me that no fee is set and adds no charge
- [ ] Given a charge already created for the allocation, when I record check-in again, then no duplicate charge is added

**Tested By:** ____________  
**Date:** ____________

---

## Student Functions

### US-06: Submit Accommodation Application
**Status:** ⬜

**Test Cases:**
- [ ] Given I have no active application or room, when I submit the form with required fields, then the application is saved with status Pending
- [ ] Given I already have a Pending application or an allocated room, when I try to apply, then the system refuses

**Tested By:** ____________  
**Date:** ____________

---

### US-13: View Room and Fee Balance
**Status:** ⬜

**Test Cases:**
- [ ] Given I am allocated, when I open My Room, then I see block, room number and check-in date
- [ ] Given payments exist, when I open My Fees, then I see charges, payments and the remaining balance

**Tested By:** ____________  
**Date:** ____________

---

### US-14: Submit Maintenance Request
**Status:** ⬜

**Test Cases:**
- [ ] Given I have a room, when I submit a description and category, then the request is saved with status Pending
- [ ] Given I have no allocated room, when I try to submit, then the system refuses

**Tested By:** ____________  
**Date:** ____________

---

## Shared Functions

### US-17: Announcements
**Status:** ⬜

**Test Cases:**
- [ ] Given a title and message, when I publish (as Admin or Warden), then Students see it on their dashboard
- [ ] Given an empty title or message, when I publish, then a validation error is shown

**Tested By:** ____________  
**Date:** ____________

---

## Business Rules Verification

Verify these business rules are enforced across all relevant user stories:

- [ ] **BR-01:** Room capacity never exceeded (US-08, US-10)
- [ ] **BR-02:** Student has at most one active allocation (US-08)
- [ ] **BR-03:** Student with Pending application or active allocation cannot apply (US-06)
- [ ] **BR-04:** Only Approved applicants can be allocated (US-07, US-08)
- [ ] **BR-05:** Room/block names unique within parent (US-03, US-04)
- [ ] **BR-06:** Room Under Maintenance cannot be allocated (US-05)
- [ ] **BR-07:** Fee must be greater than zero (US-11, US-20)
- [ ] **BR-08:** Payment must be valid and unique receipt number (US-12)
- [ ] **BR-09:** Check-out warning for outstanding balance (US-09)
- [ ] **BR-10:** Maintenance request requires allocated room (US-14)
- [ ] **BR-11:** Username unique, password ≥8 chars hashed (US-01, US-02, US-19)
- [ ] **BR-12:** Visitor exit time ≥ entry time (US-16)

---

## Non-Functional Requirements Testing

### NFR-01 & NFR-02: Security
- [ ] Passwords stored hashed (check database)
- [ ] JWT authentication working
- [ ] Role-based authorization enforced server-side
- [ ] Student cannot access Admin endpoints

### NFR-03: Data Validation
- [ ] Server-side validation for all inputs
- [ ] Clear error messages for invalid data

### NFR-04: Data Integrity
- [ ] Primary keys defined
- [ ] Foreign keys enforced
- [ ] Constraints working (unique, not null, check)

### NFR-05 & NFR-06: Usability
- [ ] Consistent layout across pages
- [ ] Clear feedback after every action
- [ ] Loading states shown
- [ ] Empty states handled

### NFR-07: Responsiveness
- [ ] Works on desktop (1920x1080)
- [ ] Works on tablet (768px)
- [ ] Works on mobile (375px)
- [ ] Form fields keyboard-accessible

### NFR-08: Performance
- [ ] List pages load within 3 seconds
- [ ] Search responds quickly

### NFR-09: Maintainability
- [ ] Layered architecture (Controllers → Services → Data)
- [ ] Swagger documentation accessible
- [ ] README has clear run instructions

### NFR-10: Compatibility
- [ ] Works in Chrome
- [ ] Works in Edge
- [ ] Works in Firefox

---

## Final Demo Checklist

Before the demo on January 06, 2027:

- [ ] All 20 user stories tested and passing
- [ ] All 12 business rules verified
- [ ] Database has realistic seed data
- [ ] All 3 role dashboards working
- [ ] No console errors in browser
- [ ] No unhandled exceptions in server logs
- [ ] Git repository has commits from all team members
- [ ] README instructions tested on fresh machine
- [ ] Swagger documentation accessible
- [ ] Demo script prepared and rehearsed

---

## Notes

Use this space to record any bugs found during testing:

```
Bug 1: [Description]
User Story: US-XX
Severity: High/Medium/Low
Status: Open/Fixed
Fixed By: [Name]
Fixed On: [Date]

Bug 2: ...
```

---

**Last Updated:** December 2026  
**Testing Team:** All team members
