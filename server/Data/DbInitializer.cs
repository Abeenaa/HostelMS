using HostelManagementSystem.Models;
using HostelManagementSystem.Helpers;

namespace HostelManagementSystem.Data;

// Seeds the database with initial test data
public static class DbInitializer
{
    public static void Initialize(HostelDbContext context)
    {
        context.Database.EnsureCreated();
        
        if (context.AppUsers.Any())
        {
            return;
        }
        
        var users = new AppUser[]
        {
            new AppUser
            {
                Username = "admin",
                PasswordHash = PasswordHelper.HashPassword("Admin@123"),
                FullName = "System Administrator",
                Role = "Administrator",
                Email = "admin@hostel.edu.et",
                Phone = "0911234567",
                IsActive = true
            },
            new AppUser
            {
                Username = "warden1",
                PasswordHash = PasswordHelper.HashPassword("Warden@123"),
                FullName = "John Doe",
                Role = "Warden",
                Email = "warden1@hostel.edu.et",
                Phone = "0911234568",
                IsActive = true
            },
            new AppUser
            {
                Username = "warden2",
                PasswordHash = PasswordHelper.HashPassword("Warden@123"),
                FullName = "Jane Smith",
                Role = "Warden",
                Email = "warden2@hostel.edu.et",
                Phone = "0911234569",
                IsActive = true
            },
            new AppUser
            {
                Username = "student1",
                PasswordHash = PasswordHelper.HashPassword("Student@123"),
                FullName = "Abebe Kebede",
                Role = "Student",
                Email = "abebe.kebede@student.edu.et",
                Phone = "0921234567",
                IsActive = true
            },
            new AppUser
            {
                Username = "student2",
                PasswordHash = PasswordHelper.HashPassword("Student@123"),
                FullName = "Almaz Tadesse",
                Role = "Student",
                Email = "almaz.tadesse@student.edu.et",
                Phone = "0921234568",
                IsActive = true
            },
            new AppUser
            {
                Username = "student3",
                PasswordHash = PasswordHelper.HashPassword("Student@123"),
                FullName = "Chaltu Girma",
                Role = "Student",
                Email = "chaltu.girma@student.edu.et",
                Phone = "0921234569",
                IsActive = true
            }
        };
        
        context.AppUsers.AddRange(users);
        context.SaveChanges();
        
        var students = new Student[]
        {
            new Student
            {
                UserId = users[3].UserId, // student1
                StudentNo = "STU/0001/15",
                Department = "Software Engineering",
                YearOfStudy = 3,
                EmergencyContact = "0911111111"
            },
            new Student
            {
                UserId = users[4].UserId, // student2
                StudentNo = "STU/0002/15",
                Department = "Computer Science",
                YearOfStudy = 2,
                EmergencyContact = "0922222222"
            },
            new Student
            {
                UserId = users[5].UserId, // student3
                StudentNo = "STU/0003/15",
                Department = "Information Systems",
                YearOfStudy = 4,
                EmergencyContact = "0933333333"
            }
        };
        
        context.Students.AddRange(students);
        context.SaveChanges();
        
        var hostels = new Hostel[]
        {
            new Hostel
            {
                HostelName = "Main Campus Hostel",
                Address = "Haramaya University, Main Campus"
            },
            new Hostel
            {
                HostelName = "Female Hostel",
                Address = "Haramaya University, East Campus"
            }
        };
        
        context.Hostels.AddRange(hostels);
        context.SaveChanges();
        
        var blocks = new Block[]
        {
            new Block { HostelId = hostels[0].HostelId, BlockName = "Block A" },
            new Block { HostelId = hostels[0].HostelId, BlockName = "Block B" },
            new Block { HostelId = hostels[1].HostelId, BlockName = "Block C" },
            new Block { HostelId = hostels[1].HostelId, BlockName = "Block D" }
        };
        
        context.Blocks.AddRange(blocks);
        context.SaveChanges();
        
        var roomTypes = new RoomType[]
        {
            new RoomType { TypeName = "Single", FeeAmount = 1500.00m },
            new RoomType { TypeName = "Double", FeeAmount = 1200.00m },
            new RoomType { TypeName = "Shared (4-bed)", FeeAmount = 800.00m }
        };
        
        context.RoomTypes.AddRange(roomTypes);
        context.SaveChanges();
        
        var rooms = new List<Room>();
        
        for (int i = 1; i <= 10; i++)
        {
            rooms.Add(new Room
            {
                BlockId = blocks[0].BlockId,
                RoomTypeId = roomTypes[i % 3].RoomTypeId,
                RoomNumber = $"A{i:D3}",
                Capacity = i % 3 == 0 ? 1 : (i % 3 == 1 ? 2 : 4),
                Status = "Available"
            });
        }
        
        for (int i = 1; i <= 10; i++)
        {
            rooms.Add(new Room
            {
                BlockId = blocks[1].BlockId,
                RoomTypeId = roomTypes[i % 3].RoomTypeId,
                RoomNumber = $"B{i:D3}",
                Capacity = i % 3 == 0 ? 1 : (i % 3 == 1 ? 2 : 4),
                Status = "Available"
            });
        }
        
        for (int i = 1; i <= 8; i++)
        {
            rooms.Add(new Room
            {
                BlockId = blocks[2].BlockId,
                RoomTypeId = roomTypes[1].RoomTypeId,
                RoomNumber = $"C{i:D3}",
                Capacity = 2,
                Status = "Available"
            });
        }
        
        context.Rooms.AddRange(rooms);
        context.SaveChanges();
        
        var application = new Application
        {
            StudentId = students[0].StudentId,
            Remarks = "I need accommodation for the upcoming semester.",
            Status = "Pending",
            SubmittedAt = DateTime.UtcNow.AddDays(-2)
        };
        
        context.Applications.Add(application);
        context.SaveChanges();
        
        var announcements = new Announcement[]
        {
            new Announcement
            {
                Title = "Welcome to Hostel Management System",
                Message = "This is a demo announcement. All students are requested to maintain cleanliness in their rooms and common areas.",
                PostedBy = users[0].UserId,
                PublishedAt = DateTime.UtcNow.AddDays(-1)
            },
            new Announcement
            {
                Title = "Maintenance Schedule",
                Message = "Block A will undergo routine maintenance on Saturday from 9 AM to 12 PM. Please plan accordingly.",
                PostedBy = users[1].UserId,
                PublishedAt = DateTime.UtcNow
            }
        };
        
        context.Announcements.AddRange(announcements);
        context.SaveChanges();
    }
}
