# Server Setup Guide - Phase 1 Sprint 1.1

## ✅ What We've Completed

```
✅ ASP.NET Core Web API project structure
✅ All 14 Models created (matching database schema)
✅ HostelDbContext configured (relationships, constraints)
✅ Helpers created (JWT, Password)
✅ DbInitializer created (seed data)
✅ Program.cs configured (DI, JWT auth, Swagger, CORS)
✅ appsettings.json configured
```

---

## 🚀 Next Steps: Run the Project

### **Prerequisites**

1. **.NET 8.0 SDK**
   - Download: https://dotnet.microsoft.com/download/dotnet/8.0
   - Choose: ".NET 8.0 SDK" (not Runtime)
   - Install and restart terminal

2. **SQL Server**
   - Option 1: SQL Server LocalDB (comes with Visual Studio)
   - Option 2: SQL Server Express (standalone)
   - Option 3: SQL Server Developer Edition
   
   Download: https://www.microsoft.com/sql-server/sql-server-downloads

3. **Verify Installation**
   ```bash
   dotnet --version    # Should show 8.0.x
   ```

---

## 📋 Step-by-Step Execution

### **Step 1: Restore NuGet Packages**

```bash
cd c:\Users\User\Desktop\HostelMS\server
dotnet restore
```

**Expected output:**
```
Restore succeeded
```

---

### **Step 2: Create Database Migration**

```bash
dotnet ef migrations add InitialCreate
```

**Expected output:**
```
Build succeeded
Done. To undo this action, use 'dotnet ef migrations remove'
```

This creates a `Migrations/` folder with migration files.

---

### **Step 3: Apply Migration to Database**

```bash
dotnet ef database update
```

**Expected output:**
```
Applying migration '20261220_InitialCreate'
Done
```

This creates the `HostelManagementDB` database with all 14 tables.

---

### **Step 4: Run the API**

```bash
dotnet run
```

**Expected output:**
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:7001
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5001
```

---

### **Step 5: Test the API**

Open your browser and navigate to:

```
https://localhost:7001/swagger
```

You should see the **Swagger UI** with all API endpoints.

---

## 🧪 Testing Authentication

### **1. Login as Administrator**

**Endpoint:** `POST /api/auth/login`

**Request Body:**
```json
{
  "username": "admin",
  "password": "Admin@123"
}
```

**Expected Response:**
```json
{
  "success": true,
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "userId": 1,
    "username": "admin",
    "fullName": "System Administrator",
    "role": "Administrator"
  }
}
```

### **2. Use the Token**

1. Copy the token from the response
2. In Swagger UI, click the **Authorize** button (top right)
3. Enter: `Bearer <your-token-here>`
4. Click **Authorize**

Now you can test protected endpoints!

---

## 🎯 Sprint 1.1 Verification Checklist

- [ ] `dotnet --version` shows 8.0.x
- [ ] `dotnet restore` succeeds
- [ ] `dotnet ef migrations add InitialCreate` creates migration
- [ ] `dotnet ef database update` creates database
- [ ] `dotnet run` starts the server
- [ ] https://localhost:7001/swagger opens Swagger UI
- [ ] Can login as admin (admin / Admin@123)
- [ ] JWT token is returned
- [ ] Database has seed data:
  - [ ] 6 AppUsers (1 admin, 2 wardens, 3 students)
  - [ ] 3 Students with details
  - [ ] 2 Hostels
  - [ ] 4 Blocks
  - [ ] 3 RoomTypes with fees
  - [ ] 28 Rooms across blocks
  - [ ] 1 Pending Application
  - [ ] 2 Announcements

---

## 🔧 Troubleshooting

### **Error: "dotnet command not found"**
- .NET SDK not installed or not in PATH
- Install .NET 8.0 SDK and restart terminal

### **Error: "No executable found matching command 'dotnet-ef'"**
```bash
dotnet tool install --global dotnet-ef
```

### **Error: "Cannot open database"**
- SQL Server not running
- Check connection string in `appsettings.json`
- Verify SQL Server service is started

### **Error: "Port already in use"**
- Another app is using port 7001 or 5001
- Change ports in `Properties/launchSettings.json`

### **Error: "Migration already applied"**
```bash
# Delete database and start fresh
dotnet ef database drop --force
dotnet ef database update
```

---

## 📁 Project Structure Verification

```
server/
├── Controllers/           (empty - will add in Sprint 1.2)
├── Services/              (empty - will add in Sprint 1.2)
├── DTOs/
│   ├── Request/          (empty - will add in Sprint 1.2)
│   └── Response/         (empty - will add in Sprint 1.2)
├── Data/
│   ├── HostelDbContext.cs      ✅
│   ├── DbInitializer.cs        ✅
│   └── Migrations/              (created after migration)
├── Models/
│   ├── AppUser.cs               ✅
│   ├── Student.cs               ✅
│   ├── Hostel.cs                ✅
│   ├── Block.cs                 ✅
│   ├── Room.cs                  ✅
│   ├── RoomType.cs              ✅
│   ├── Application.cs           ✅
│   ├── Allocation.cs            ✅
│   ├── RoomAssignment.cs        ✅
│   ├── Charge.cs                ✅
│   ├── Payment.cs               ✅
│   ├── MaintenanceRequest.cs    ✅
│   ├── VisitorLog.cs            ✅
│   └── Announcement.cs          ✅
├── Helpers/
│   ├── JwtHelper.cs             ✅
│   └── PasswordHelper.cs        ✅
├── Middleware/           (empty - will add if needed)
├── HostelManagementSystem.csproj ✅
├── Program.cs                     ✅
├── appsettings.json              ✅
└── SETUP_GUIDE.md                ✅ (this file)
```

---

## ✅ Definition of Done - Sprint 1.1

**All criteria must be met:**

- [x] All 14 models created with proper relationships
- [ ] Database created via `dotnet ef database update`
- [ ] Seed data populates (admin, warden1, student1, hostels, rooms)
- [ ] JWT token generation working
- [ ] Password hashing/verification working
- [ ] Swagger UI accessible at /swagger
- [ ] Can run `dotnet run` without errors
- [ ] Can login and receive JWT token

---

## 🎯 Next Sprint: Sprint 1.2 (Authentication)

Once Sprint 1.1 is verified, we'll implement:
- DTOs (LoginRequest, LoginResponse, ChangePasswordRequest)
- IAuthService & AuthService
- AuthController
- Test US-01 and US-19

---

**Current Status:** ✅ Code Complete, Waiting for .NET SDK Installation

**Estimated Time to Complete Sprint 1.1:** 15 minutes (after .NET SDK installed)
