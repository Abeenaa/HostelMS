# Hostel Management System

A full-stack web application for managing student hostel operations including room allocation, fee management, maintenance requests, and visitor tracking.

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![React](https://img.shields.io/badge/React-18-61DAFB?logo=react&logoColor=black)](https://reactjs.org/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-2022-CC2927?logo=microsoftsqlserver)](https://www.microsoft.com/sql-server)

## 🚀 Quick Start

```bash
# 1. Clone and navigate
git clone https://github.com/your-username/HostelMS.git
cd HostelMS

# 2. Start the server (Terminal 1)
cd server
dotnet restore
dotnet ef database update
dotnet run

# 3. Start the client (Terminal 2)
cd client
npm install
npm start

# 4. Login at http://localhost:3000
# Default Admin: admin / Admin@123
```

## Team Members

- Abenezer Endalew (0066/15)
- Amerti Tesfa (0135/15)
- Lalisa Merga (0666/15)
- Debela Kebede (0301/15)
- Gelana Zerihun (0469/15)

## Technology Stack

- **Backend**: ASP.NET Core Web API (.NET 8.0)
- **Frontend**: React 18 with React Router
- **Database**: SQL Server (LocalDB for development)
- **Authentication**: JWT tokens with role-based authorization
- **ORM**: Entity Framework Core

## Project Structure

```
HostelMS/
├── server/                     # ASP.NET Core Web API
│   ├── Controllers/           # API endpoints
│   ├── Services/              # Business logic layer
│   ├── Data/                  # EF Core context, repositories, migrations
│   ├── Models/                # Domain entities
│   ├── DTOs/                  # Data Transfer Objects
│   └── Program.cs             # Application entry point
├── client/                     # React application
│   ├── src/
│   │   ├── components/        # Reusable React components
│   │   ├── pages/             # Page components
│   │   ├── services/          # API service layer
│   │   ├── context/           # React context (auth, etc.)
│   │   └── App.jsx            # Main app component
│   └── package.json
├── database/                   # Database scripts and documentation
│   ├── schema.sql             # Database schema DDL
│   ├── seed-data.sql          # Initial seed data
│   └── data-dictionary.md     # Complete data dictionary
└── docs/                       # Project documentation
    └── Mini-SRS.pdf           # Software Requirements Specification
```

## Prerequisites

Before running the application, ensure you have:

1. **.NET 8.0 SDK** or later
   - Download from: https://dotnet.microsoft.com/download
   - Verify installation: `dotnet --version`

2. **Node.js 18+** (for React frontend)
   - Download from: https://nodejs.org/
   - Verify installation: `node --version`

3. **SQL Server**
   - SQL Server Express or LocalDB (included with Visual Studio)
   - Or SQL Server Developer Edition
   - Download from: https://www.microsoft.com/sql-server/sql-server-downloads

4. **Git** (for version control)

## Detailed Setup Instructions

### 1. Clone the Repository

```bash
git clone https://github.com/your-username/HostelMS.git
cd HostelMS
```

### 2. Server Setup (Backend API)

```bash
cd server

# Restore NuGet packages
dotnet restore

# Update the connection string in appsettings.json
# Edit appsettings.json and set the ConnectionStrings:DefaultConnection

# Apply database migrations
dotnet ef database update

# Run the API
dotnet run
```

The API will start on `https://localhost:7001` (HTTPS) and `http://localhost:5001` (HTTP).

Swagger documentation will be available at: `https://localhost:7001/swagger`

### 3. Client Setup (Frontend)

```bash
cd client

# Install dependencies
npm install

# Update API URL if needed in src/services/api.js

# Start development server
npm start
```

The React app will start on `http://localhost:3000`.

### 4. Database Setup (Alternative Method)

If you prefer to run SQL scripts manually:

```bash
# From the database/ folder
# 1. Run schema.sql to create tables
# 2. Run seed-data.sql to populate initial data
```

## Default Login Credentials

After running seed data, use these accounts:

| Role | Username | Password |
|------|----------|----------|
| Administrator | admin | Admin@123 |
| Warden | warden1 | Warden@123 |
| Student | student1 | Student@123 |

**⚠️ Change these passwords immediately in production!**

## User Roles and Features

### Administrator
- Manage hostels, blocks, and rooms
- Create and deactivate user accounts
- Approve/reject accommodation applications
- Set fee rates per room type
- View all reports (occupancy, payments, maintenance)
- Post announcements

### Warden
- Allocate approved students to rooms
- Record check-in, check-out, and room transfers
- Record fee payments
- Update maintenance request status
- Log visitor entries and exits
- Post announcements

### Student (Resident)
- Submit accommodation applications
- View room allocation and check-in details
- View fee balance and payment history
- Submit maintenance requests
- Track maintenance request status
- Read announcements

## API Documentation

Once the backend is running, access the Swagger UI at:

```
https://localhost:7001/swagger
```

All endpoints require authentication via JWT tokens (except login).

### Authentication Flow

1. POST `/api/auth/login` with username and password
2. Receive JWT token in response
3. Include token in Authorization header: `Bearer <token>`
4. Access role-protected endpoints

## Development Workflow

### Running Both Server and Client

**Terminal 1 (Server):**
```bash
cd server
dotnet run
```

**Terminal 2 (Client):**
```bash
cd client
npm start
```

### Database Migrations

When you modify entity models:

```bash
cd server

# Create a new migration
dotnet ef migrations add <MigrationName>

# Apply to database
dotnet ef database update

# Rollback last migration
dotnet ef database update <PreviousMigrationName>
```

### Code Style

- **Server**: Follow C# naming conventions (PascalCase for classes/methods, camelCase for parameters)
- **Client**: ESLint configuration with React best practices
- **Commits**: Use meaningful commit messages describing the change

## Testing the System

The system implements all 20 user stories from the Mini SRS. For the complete testing checklist, see `docs/Testing-Checklist.md`.

### Key Business Rules Enforced

- ✅ Room capacity never exceeded (BR-01)
- ✅ One active allocation per student (BR-02)
- ✅ Approval required before allocation (BR-04)
- ✅ Payment cannot exceed balance (BR-08)
- ✅ All 12 business rules from Mini SRS enforced server-side

## Troubleshooting

### Server Issues

**Error: "Cannot connect to SQL Server"**
- Verify SQL Server is running
- Check connection string in `appsettings.json`
- Ensure database exists or run migrations

**Error: "Migration already applied"**
- Delete database and re-apply: `dotnet ef database drop` then `dotnet ef database update`

### Client Issues

**Error: "Network Error / API not responding"**
- Ensure server is running on port 7001/5001
- Check CORS settings in server `Program.cs`
- Verify API base URL in `src/services/api.js`

**Error: "Module not found"**
- Run `npm install` again
- Delete `node_modules` and `package-lock.json`, then `npm install`

## Security Considerations

- Passwords are hashed using BCrypt with salt
- JWT tokens expire after 24 hours
- Role-based authorization enforced on all protected endpoints
- Input validation on both client and server
- SQL injection prevention via parameterized queries (EF Core)
- No secrets committed to repository

## Future Enhancements

Out-of-scope features documented in Mini SRS: online payments, SMS/email notifications, native mobile app, biometric access, university system integration, meal management.

## Course Project Information

**Course**: Event-Driven Programming  
**Institution**: Haramaya University, Department of Software Engineering  
**Instructor**: Mr. Gizachew Belayneh  
**Submission Date**: January 06, 2027

## License

This project is developed as a course project for academic purposes.

## Support and Contact

For issues or questions, contact the development team through the course instructor.
