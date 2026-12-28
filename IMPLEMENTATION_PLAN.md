# Hostel Management System - Implementation Plan

## Project Overview

**Timeline:** 4 weeks (December 09, 2026 - January 06, 2027)  
**Team Size:** 5 developers  
**Methodology:** Agile with feature-based development  
**Deliverables:** 20 user stories, 12 business rules enforced

---

## Development Principles

### 1. **Code Quality Standards**
- ✅ Write clean, readable code (meaningful names, no magic numbers)
- ✅ Follow SOLID principles (especially Single Responsibility)
- ✅ DRY (Don't Repeat Yourself) - extract common logic
- ✅ Separation of concerns (Controller → Service → Repository/DbContext → Database)
- ✅ Fail fast - validate early, return errors clearly

### 2. **Git Workflow**
```
main (protected)
  ↓
develop (integration branch)
  ↓
feature/us-01-login
feature/us-02-user-management
...
```

**Commit Message Format:**
```
US-01: Implement JWT authentication with role-based access
US-04: Add room capacity validation in RoomService
FIX: Resolve payment calculation bug in check-out flow
REFACTOR: Extract common validation to ValidationHelper
```

### 3. **Testing Strategy**
- Manual testing against acceptance criteria after each user story
- Test business rules rigorously (BR-01 to BR-12)
- Use Swagger for API endpoint testing
- Cross-browser testing (Chrome, Edge, Firefox)

### 4. **Code Review**
- Every feature branch reviewed by at least one teammate before merging
- Check: logic correctness, naming, error handling, security

---

## Implementation Phases

### **Phase 1: Foundation (Week 1 - Dec 09-15)**
*Goal: Set up infrastructure, authentication, and core entities*

#### Sprint 1.1: Server Foundation (Days 1-3)
**Priority: Critical** | **Estimated: 3 days**

**Tasks:**
1. Set up ASP.NET Core Web API project
2. Install NuGet packages (EF Core, JWT, BCrypt, Swashbuckle)
3. Configure appsettings.json (connection string, JWT settings)
4. Create all 12 Models (domain entities)
5. Create HostelDbContext with entity configurations
6. Create initial migration
7. Create DbInitializer with seed data
8. Configure Program.cs (services, middleware, CORS, auth)

**Files to Create:**
- Models/ (12 entity files)
- Data/HostelDbContext.cs
- Data/DbInitializer.cs
- Helpers/JwtHelper.cs
- Helpers/PasswordHelper.cs
- Program.cs

**Definition of Done:**
- [ ] All models created with proper relationships
- [ ] Database created via dotnet ef database update
- [ ] Seed data populates (admin, warden1, student1)
- [ ] JWT token generation working
- [ ] Password hashing/verification working
- [ ] Swagger UI accessible at /swagger

---

#### Sprint 1.2: Authentication (US-01, US-19) (Days 4-5)
**Priority: High** | **Estimated: 2 days**

**Tasks:**
1. Create DTOs (LoginRequest, LoginResponse, ChangePasswordRequest)
2. Create IAuthService interface and AuthService implementation
3. Create AuthController (Login, ChangePassword endpoints)
4. Add [Authorize] attribute support
5. Test with Swagger

**API Endpoints:**
- POST /api/auth/login
- POST /api/auth/change-password

**Definition of Done:**
- [ ] Admin can login and receive JWT token
- [ ] Token contains userId, username, role claims
- [ ] Invalid credentials return 401 Unauthorized
- [ ] Deactivated accounts cannot login
- [ ] User can change password with correct current password
- [ ] All acceptance criteria for US-01 and US-19 pass

---

### **Phase 2: Core Features (Week 2 - Dec 16-22)**
*Goal: Implement hostel/room management, user accounts, applications*

#### Sprint 2.1: User Management (US-02) (Day 6)
**Priority: High** | **Estimated: 1 day**

**API Endpoints:**
- GET /api/users [Admin only]
- POST /api/users [Admin only]
- PUT /api/users/{id} [Admin only]
- DELETE /api/users/{id} [Admin only - soft delete]

**Business Rules:**
- BR-11: Username must be unique
- BR-11: Password >= 8 characters, stored hashed
- Deactivated users cannot login

**Definition of Done:**
- [ ] Admin can create Warden and Student accounts
- [ ] Duplicate username rejected with clear error
- [ ] Admin can deactivate accounts
- [ ] All acceptance criteria for US-02 pass

---

#### Sprint 2.2: Hostel & Room Management (US-03, US-04, US-05) (Days 7-9)
**Priority: High** | **Estimated: 3 days**

**API Endpoints:**
- GET/POST/PUT /api/hostels [Admin only]
- GET/POST/PUT /api/blocks [Admin only]
- GET/POST/PUT /api/rooms [Admin only]
- PUT /api/rooms/{id}/status [Admin only]

**Business Rules:**
- BR-05: Room number unique within block, Block name unique within hostel
- BR-06: Room under maintenance cannot be allocated
- Capacity must be > 0

**Definition of Done:**
- [ ] Admin can create hostels, blocks, and rooms
- [ ] Duplicate names rejected
- [ ] Room status (Available, Full, Under Maintenance) working
- [ ] All acceptance criteria for US-03, US-04, US-05 pass

---

#### Sprint 2.3: Applications (US-06, US-07) (Days 10-11)
**Priority: High** | **Estimated: 2 days**

**API Endpoints:**
- POST /api/applications [Student only]
- GET /api/applications/my [Student only]
- GET /api/applications [Admin only]
- PUT /api/applications/{id}/approve [Admin only]
- PUT /api/applications/{id}/reject [Admin only]

**Business Rules:**
- BR-03: Student with Pending application or active allocation cannot apply
- BR-04: Rejection must include a reason

**Definition of Done:**
- [ ] Student can submit application (if no pending/active)
- [ ] Admin can approve/reject applications
- [ ] Student sees application decision
- [ ] All acceptance criteria for US-06, US-07 pass

---

### **Phase 3: Allocation & Finance (Week 3 - Dec 23-29)**
*Goal: Room allocation, fees, payments*

#### Sprint 3.1: Room Allocation (US-08, US-09, US-10) (Days 12-14)
**Priority: High** | **Estimated: 3 days**

**API Endpoints:**
- POST /api/allocations [Warden only]
- POST /api/allocations/{id}/checkin [Warden only]
- POST /api/allocations/{id}/checkout [Warden only]
- POST /api/allocations/{id}/transfer [Warden only]

**Business Rules:**
- BR-01: Room capacity never exceeded
- BR-02: One active allocation per student
- BR-04: Only approved students can be allocated
- BR-09: Check-out warning for outstanding balance

**Definition of Done:**
- [ ] Warden can allocate approved student to available room
- [ ] Capacity validation works
- [ ] Check-in records date and auto-charges fee (US-20)
- [ ] Check-out frees bed and shows warning if balance > 0
- [ ] Transfer moves student between rooms
- [ ] All acceptance criteria for US-08, US-09, US-10 pass

---

#### Sprint 3.2: Fees & Payments (US-11, US-12, US-13, US-20) (Days 15-17)
**Priority: High** | **Estimated: 3 days**

**API Endpoints:**
- GET/POST/PUT /api/room-types [Admin only]
- POST /api/payments [Warden only]
- GET /api/payments/student/{id} [Warden, Student(own)]
- GET /api/allocations/my [Student only]

**Business Rules:**
- BR-07: Fee > 0, charged once at check-in
- BR-08: Payment > 0, not exceeding balance, unique receipt

**Definition of Done:**
- [ ] Admin can set fee per room type
- [ ] Check-in auto-charges the fee (US-20)
- [ ] Warden can record payment with receipt
- [ ] Payment reduces balance
- [ ] Student sees room, charges, payments, balance
- [ ] All acceptance criteria for US-11, US-12, US-13, US-20 pass

---

### **Phase 4: Maintenance & Visitors (Week 4 - Dec 30-Jan 2)**
*Goal: Maintenance requests, visitor logs, announcements*

#### Sprint 4.1: Maintenance Requests (US-14, US-15) (Days 18-19)
**Priority: Medium** | **Estimated: 2 days**

**API Endpoints:**
- POST /api/maintenance [Student only]
- GET /api/maintenance/my [Student only]
- GET /api/maintenance [Warden only]
- PUT /api/maintenance/{id}/status [Warden only]

**Business Rules:**
- BR-10: Only students with allocated room can submit

**Definition of Done:**
- [ ] Student can submit maintenance request
- [ ] Warden can update status (Pending → In Progress → Resolved)
- [ ] Student sees current status
- [ ] All acceptance criteria for US-14, US-15 pass

---

#### Sprint 4.2: Visitors & Announcements (US-16, US-17) (Days 20-21)
**Priority: Low** | **Estimated: 2 days**

**API Endpoints:**
- POST /api/visitors [Warden only]
- PUT /api/visitors/{id}/exit [Warden only]
- GET /api/visitors [Warden only]
- POST /api/announcements [Admin, Warden]
- GET /api/announcements [All roles]

**Business Rules:**
- BR-12: Exit time >= Entry time

**Definition of Done:**
- [ ] Warden can log visitor entry/exit
- [ ] Exit time validation works
- [ ] Admin/Warden can post announcements
- [ ] Students see announcements
- [ ] All acceptance criteria for US-16, US-17 pass

---

#### Sprint 4.3: Reports (US-18) (Day 22)
**Priority: Medium** | **Estimated: 1 day**

**API Endpoints:**
- GET /api/reports/occupancy [Admin only]
- GET /api/reports/payments?startDate&endDate [Admin only]
- GET /api/reports/maintenance [Admin only]
- GET /api/search/students?query [Admin, Warden]
- GET /api/search/rooms?query [Admin, Warden]

**Definition of Done:**
- [ ] Occupancy report shows total/occupied/available per block
- [ ] Payment report shows collected/outstanding
- [ ] Maintenance report shows counts by status
- [ ] Search works for students and rooms
- [ ] All acceptance criteria for US-18 pass

---

### **Phase 5: Client (React) (Parallel with Server)**
*Goal: Build user interface for all 3 roles*

#### Sprint 5.1: Client Foundation (Days 1-3)
**Tasks:**
- Set up React project (Vite or Create React App)
- Install dependencies (react-router-dom, axios)
- Create folder structure
- Create AuthContext
- Create API service layer (axios instance with interceptors)
- Create common components (Button, Input, Table, Modal, etc.)
- Create layout components (Navbar, Sidebar, Footer)

**Definition of Done:**
- [ ] React app runs on localhost:3000
- [ ] API service configured to call localhost:7001
- [ ] AuthContext manages login state
- [ ] Common components ready

---

#### Sprint 5.2: Authentication Pages (Days 4-5)
**Tasks:**
- Create Login page
- Create ChangePassword page
- Implement login flow (save token, redirect by role)
- Implement protected routes

**Definition of Done:**
- [ ] User can login and see role-specific dashboard
- [ ] Token stored in localStorage
- [ ] Protected routes redirect to login if not authenticated

---

#### Sprint 5.3: Admin Pages (Days 6-12)
**Tasks:**
- AdminDashboard.jsx (summary cards)
- ManageUsers.jsx (US-02)
- ManageHostels.jsx (US-03)
- ManageRooms.jsx (US-04, US-05)
- ManageFees.jsx (US-11)
- ApplicationsList.jsx (US-07)
- Reports.jsx (US-18)
- Announcements.jsx (US-17)

**Definition of Done:**
- [ ] All admin user stories functional from UI
- [ ] Forms have validation
- [ ] Success/error messages shown

---

#### Sprint 5.4: Warden Pages (Days 13-17)
**Tasks:**
- WardenDashboard.jsx
- Allocations.jsx (US-08, US-09, US-10)
- Payments.jsx (US-12)
- Maintenance.jsx (US-15)
- Visitors.jsx (US-16)
- Announcements.jsx (US-17)

**Definition of Done:**
- [ ] All warden user stories functional from UI

---

#### Sprint 5.5: Student Pages (Days 18-20)
**Tasks:**
- StudentDashboard.jsx
- ApplyRoom.jsx (US-06)
- MyRoom.jsx (US-13)
- MyFees.jsx (US-13)
- MyMaintenance.jsx (US-14)
- Announcements.jsx (view only)

**Definition of Done:**
- [ ] All student user stories functional from UI

---

### **Phase 6: Integration & Testing (Jan 3-5)**
*Goal: End-to-end testing, bug fixes, demo preparation*

#### Day 23-24: Integration Testing
- Test all 20 user stories end-to-end
- Verify all 12 business rules
- Fix bugs
- Test on different browsers

#### Day 25: Demo Preparation
- Prepare demo script
- Rehearse presentation
- Ensure database has realistic seed data
- Code freeze
- Final commit and push

---

## Technical Implementation Guidelines

### Server-Side Architecture

**Layered Structure:**
```
Request → Controller → Service → DbContext → Database
         ↓            ↓          ↓
         DTOs      Business     EF Core
                   Logic        Queries
```

**Example Flow (US-08: Allocate Room):**
```csharp
1. POST /api/allocations
2. AllocationsController.AllocateRoom(AllocateRoomRequest dto)
   - Validates [Authorize(Roles = "Warden")]
   - Calls _allocationService.AllocateRoom(dto)
3. AllocationService.AllocateRoom(AllocateRoomRequest dto)
   - Checks student is Approved (BR-04)
   - Checks room has free capacity (BR-01)
   - Checks student has no active allocation (BR-02)
   - Creates Allocation record
   - Updates room occupied count
   - Saves to database
   - Returns AllocationResponse
4. Controller returns 200 OK with response
```

### Error Handling Pattern

```csharp
public async Task<IActionResult> AllocateRoom(AllocateRoomRequest request)
{
    try
    {
        var result = await _allocationService.AllocateRoom(request);
        return Ok(new ApiResponse 
        { 
            Success = true, 
            Data = result 
        });
    }
    catch (ValidationException ex)
    {
        return BadRequest(new ApiResponse 
        { 
            Success = false, 
            Message = ex.Message 
        });
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error allocating room");
        return StatusCode(500, new ApiResponse 
        { 
            Success = false, 
            Message = "An error occurred" 
        });
    }
}
```

### Client-Side Patterns

**API Service Example:**
```javascript
// services/allocationService.js
import api from './api';

export const allocationService = {
  allocate: async (data) => {
    const response = await api.post('/allocations', data);
    return response.data;
  },
  
  checkIn: async (allocationId, data) => {
    const response = await api.post(`/allocations/${allocationId}/checkin`, data);
    return response.data;
  }
};
```

**React Component Pattern:**
```javascript
const Allocations = () => {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');
  
  const handleAllocate = async (data) => {
    try {
      setLoading(true);
      await allocationService.allocate(data);
      showSuccess('Student allocated successfully');
      refreshList();
    } catch (err) {
      setError(err.response?.data?.message || 'An error occurred');
    } finally {
      setLoading(false);
    }
  };
  
  // ... render
};
```

---

## Risk Management

| Risk | Mitigation |
|------|------------|
| Database migration conflicts | Coordinate migrations, one person runs at a time |
| Merge conflicts | Small frequent commits, feature branches |
| Missing .NET/Node.js on demo machine | Test setup on fresh machine before demo |
| Time pressure | Focus on High priority stories first (US-01-13) |
| Complex business rules | Write business logic in Service layer, test thoroughly |

---

## Definition of DONE (Project Level)

- [ ] All 20 user stories implemented and tested
- [ ] All 12 business rules enforced
- [ ] Database normalized to 3NF
- [ ] API documented in Swagger
- [ ] README has clear run instructions
- [ ] All 3 roles have working dashboards
- [ ] No unhandled exceptions
- [ ] Git repository has commits from all team members
- [ ] Demo script prepared and rehearsed

---

## Recommended Team Assignment

**Developer 1:** Server foundation, authentication, user management  
**Developer 2:** Hostel/Room management, allocations  
**Developer 3:** Fees, payments, maintenance  
**Developer 4:** Client foundation, Admin pages  
**Developer 5:** Warden & Student pages, announcements

Everyone participates in integration testing and demo preparation.

---

**Last Updated:** December 2026  
**Status:** Ready to implement
