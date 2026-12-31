# Hostel Management System

A comprehensive web-based solution for managing university hostel operations, including room allocation, fee management, maintenance tracking, and visitor logging.

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![React](https://img.shields.io/badge/React-18-61DAFB?logo=react&logoColor=black)](https://reactjs.org/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-2022-CC2927?logo=microsoftsqlserver)](https://www.microsoft.com/sql-server)

## Features

### Administrative Functions
- Hostel, block, and room management
- User account administration
- Application approval workflow
- Fee rate configuration
- System-wide reporting and analytics
- Announcement broadcasting

### Operational Functions  
- Room allocation and assignment
- Check-in and check-out processing
- Room transfer management
- Payment recording and tracking
- Maintenance request tracking
- Visitor access logging

### Student Services
- Online application submission
- Room and allocation information
- Fee balance and payment history
- Maintenance request submission
- Announcement viewing

## Quick Start

```bash
# Clone repository
git clone <repository-url>
cd HostelMS

# Server setup
cd server
dotnet restore
dotnet ef database update
dotnet run

# Client setup (new terminal)
cd client
npm install
npm start

# Access application at http://localhost:3000
# API documentation at http://localhost:5000/swagger
```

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
│   ├── Data/                  # EF Core context, migrations, seed data
│   ├── Models/                # Domain entities
│   ├── DTOs/                  # Data Transfer Objects
│   ├── Helpers/               # Utility classes
│   └── Program.cs             # Application entry point
├── client/                     # React application
│   ├── src/
│   │   ├── components/        # Reusable React components
│   │   ├── pages/             # Page components
│   │   ├── services/          # API service layer
│   │   ├── context/           # React context (auth, etc.)
│   │   └── App.jsx            # Main app component
│   └── package.json
└── README.md                   # Project documentation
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

## Prerequisites

Before running the application, ensure you have:

After running seed data, use these accounts:

| Role | Username | Password |
|------|----------|----------|
| Administrator | admin | Admin@123 |
| Warden | warden1 | Warden@123 |
| Student | student1 | Student@123 |

**⚠️ Change these passwords immediately in production!**

## User Roles and Features

**Administrator**  
Complete system control including infrastructure management, user administration, application processing, and system configuration.

**Warden**  
Operational management including room allocation, check-in/out processing, payment recording, and maintenance coordination.

**Student**  
Self-service access for applications, room information, fee tracking, and maintenance requests.

## Default Login Credentials

| Role | Username | Password |
|------|----------|----------|
| Administrator | admin | Admin@123 |
| Warden | warden1 | Warden@123 |
| Student | student1 | Student@123 |

> **Warning**: Change default passwords immediately in production environments.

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

The system implements comprehensive functionality covering user management, room allocation, fee processing, and maintenance tracking. All server-side validation and business rules are enforced through the API layer.

### Key Business Rules Enforced

- Room capacity limits strictly enforced
- Single active allocation per student
- Mandatory approval before room allocation
- Payment validation against outstanding balance
- Comprehensive server-side validation for all operations

## Project Information

Academic software engineering project demonstrating full-stack development with modern technologies and professional coding practices.

## License

Developed for academic purposes.
