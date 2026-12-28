using Microsoft.EntityFrameworkCore;
using HostelManagementSystem.Models;

namespace HostelManagementSystem.Data;

// EF Core database context with all entity configurations
public class HostelDbContext : DbContext
{
    public HostelDbContext(DbContextOptions<HostelDbContext> options) : base(options)
    {
    }
    
    public DbSet<AppUser> AppUsers { get; set; }
    public DbSet<Student> Students { get; set; }
    public DbSet<Hostel> Hostels { get; set; }
    public DbSet<Block> Blocks { get; set; }
    public DbSet<RoomType> RoomTypes { get; set; }
    public DbSet<Room> Rooms { get; set; }
    public DbSet<Application> Applications { get; set; }
    public DbSet<Allocation> Allocations { get; set; }
    public DbSet<RoomAssignment> RoomAssignments { get; set; }
    public DbSet<Charge> Charges { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<MaintenanceRequest> MaintenanceRequests { get; set; }
    public DbSet<VisitorLog> VisitorLogs { get; set; }
    public DbSet<Announcement> Announcements { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.ToTable("AppUsers");
            entity.HasKey(e => e.UserId);
            entity.Property(e => e.UserId).ValueGeneratedOnAdd();
            
            entity.HasIndex(e => e.Username).IsUnique();
            entity.Property(e => e.Username).HasMaxLength(50).IsRequired();
            entity.Property(e => e.PasswordHash).HasMaxLength(255).IsRequired();
            entity.Property(e => e.FullName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Role).HasMaxLength(20).IsRequired();
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("SYSDATETIME()");
            
            entity.HasCheckConstraint("CK_AppUser_Role", 
                "[Role] IN ('Administrator', 'Warden', 'Student')");
        });
        
        modelBuilder.Entity<Student>(entity =>
        {
            entity.ToTable("Students");
            entity.HasKey(e => e.StudentId);
            entity.Property(e => e.StudentId).ValueGeneratedOnAdd();
            
            entity.HasIndex(e => e.UserId).IsUnique();
            entity.HasIndex(e => e.StudentNo).IsUnique();
            entity.Property(e => e.StudentNo).HasMaxLength(20).IsRequired();
            entity.Property(e => e.Department).HasMaxLength(100);
            entity.Property(e => e.EmergencyContact).HasMaxLength(20);
            
            // Check constraint for YearOfStudy
            entity.HasCheckConstraint("CK_Student_YearOfStudy",
                "[YearOfStudy] IS NULL OR ([YearOfStudy] BETWEEN 1 AND 7)");
            
            entity.HasOne(s => s.User)
                .WithOne(u => u.Student)
                .HasForeignKey<Student>(s => s.UserId)
                .OnDelete(DeleteBehavior.NoAction);
        });
        
        modelBuilder.Entity<Hostel>(entity =>
        {
            entity.ToTable("Hostels");
            entity.HasKey(e => e.HostelId);
            entity.Property(e => e.HostelId).ValueGeneratedOnAdd();
            
            entity.HasIndex(e => e.HostelName).IsUnique();
            entity.Property(e => e.HostelName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Address).HasMaxLength(200);
        });
        
        modelBuilder.Entity<Block>(entity =>
        {
            entity.ToTable("Blocks");
            entity.HasKey(e => e.BlockId);
            entity.Property(e => e.BlockId).ValueGeneratedOnAdd();
            
            entity.HasIndex(e => new { e.HostelId, e.BlockName }).IsUnique();
            entity.Property(e => e.BlockName).HasMaxLength(50).IsRequired();
            
            entity.HasOne(b => b.Hostel)
                .WithMany(h => h.Blocks)
                .HasForeignKey(b => b.HostelId)
                .OnDelete(DeleteBehavior.NoAction);
        });
        
        modelBuilder.Entity<RoomType>(entity =>
        {
            entity.ToTable("RoomTypes");
            entity.HasKey(e => e.RoomTypeId);
            entity.Property(e => e.RoomTypeId).ValueGeneratedOnAdd();
            
            entity.HasIndex(e => e.TypeName).IsUnique();
            entity.Property(e => e.TypeName).HasMaxLength(50).IsRequired();
            entity.Property(e => e.FeeAmount).HasColumnType("decimal(10,2)");
            
            entity.HasCheckConstraint("CK_RoomType_FeeAmount",
                "[FeeAmount] IS NULL OR [FeeAmount] > 0");
        });
        
        modelBuilder.Entity<Room>(entity =>
        {
            entity.ToTable("Rooms");
            entity.HasKey(e => e.RoomId);
            entity.Property(e => e.RoomId).ValueGeneratedOnAdd();
            
            entity.HasIndex(e => new { e.BlockId, e.RoomNumber }).IsUnique();
            entity.Property(e => e.RoomNumber).HasMaxLength(10).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(20)
                .HasDefaultValue("Available").IsRequired();
            
            entity.HasCheckConstraint("CK_Room_Capacity",
                "[Capacity] > 0");
            entity.HasCheckConstraint("CK_Room_Status",
                "[Status] IN ('Available', 'Full', 'UnderMaintenance')");
            
            entity.HasOne(r => r.Block)
                .WithMany(b => b.Rooms)
                .HasForeignKey(r => r.BlockId)
                .OnDelete(DeleteBehavior.NoAction);
                
            entity.HasOne(r => r.RoomType)
                .WithMany(rt => rt.Rooms)
                .HasForeignKey(r => r.RoomTypeId)
                .OnDelete(DeleteBehavior.NoAction);
        });
        
        modelBuilder.Entity<Application>(entity =>
        {
            entity.ToTable("Applications");
            entity.HasKey(e => e.ApplicationId);
            entity.Property(e => e.ApplicationId).ValueGeneratedOnAdd();
            
            entity.Property(e => e.Remarks).HasMaxLength(500);
            entity.Property(e => e.Status).HasMaxLength(10)
                .HasDefaultValue("Pending").IsRequired();
            entity.Property(e => e.RejectionReason).HasMaxLength(300);
            entity.Property(e => e.SubmittedAt).HasDefaultValueSql("SYSDATETIME()");
            
            entity.HasCheckConstraint("CK_Application_Status",
                "[Status] IN ('Pending', 'Approved', 'Rejected')");
            
            entity.HasIndex(e => e.StudentId)
                .IsUnique()
                .HasFilter("[Status] = 'Pending'");
            
            entity.HasOne(a => a.Student)
                .WithMany(s => s.Applications)
                .HasForeignKey(a => a.StudentId)
                .OnDelete(DeleteBehavior.NoAction);
                
            entity.HasOne(a => a.DecidedByUser)
                .WithMany(u => u.DecidedApplications)
                .HasForeignKey(a => a.DecidedBy)
                .OnDelete(DeleteBehavior.NoAction);
        });
        
        modelBuilder.Entity<Allocation>(entity =>
        {
            entity.ToTable("Allocations");
            entity.HasKey(e => e.AllocationId);
            entity.Property(e => e.AllocationId).ValueGeneratedOnAdd();
            
            entity.HasIndex(e => e.ApplicationId).IsUnique();
            entity.Property(e => e.AllocatedAt).HasDefaultValueSql("SYSDATETIME()");
            entity.Property(e => e.CheckInDate).HasColumnType("date");
            entity.Property(e => e.CheckOutDate).HasColumnType("date");
            
            entity.Ignore(e => e.Status);
            
            entity.HasCheckConstraint("CK_Allocation_CheckOutDate",
                "[CheckOutDate] IS NULL OR ([CheckInDate] IS NOT NULL AND [CheckOutDate] >= [CheckInDate])");
            
            entity.HasOne(a => a.Application)
                .WithOne(app => app.Allocation)
                .HasForeignKey<Allocation>(a => a.ApplicationId)
                .OnDelete(DeleteBehavior.NoAction);
        });
        
        modelBuilder.Entity<RoomAssignment>(entity =>
        {
            entity.ToTable("RoomAssignments");
            entity.HasKey(e => e.AssignmentId);
            entity.Property(e => e.AssignmentId).ValueGeneratedOnAdd();
            
            entity.Property(e => e.StartDate).HasColumnType("date").IsRequired();
            entity.Property(e => e.EndDate).HasColumnType("date");
            
            entity.HasIndex(e => e.AllocationId)
                .IsUnique()
                .HasFilter("[EndDate] IS NULL");
            
            entity.HasCheckConstraint("CK_RoomAssignment_EndDate",
                "[EndDate] IS NULL OR [EndDate] >= [StartDate]");
            
            entity.HasOne(ra => ra.Allocation)
                .WithMany(a => a.RoomAssignments)
                .HasForeignKey(ra => ra.AllocationId)
                .OnDelete(DeleteBehavior.NoAction);
                
            entity.HasOne(ra => ra.Room)
                .WithMany(r => r.RoomAssignments)
                .HasForeignKey(ra => ra.RoomId)
                .OnDelete(DeleteBehavior.NoAction);
                
            entity.HasOne(ra => ra.AssignedByUser)
                .WithMany(u => u.RoomAssignments)
                .HasForeignKey(ra => ra.AssignedBy)
                .OnDelete(DeleteBehavior.NoAction);
        });
        
        modelBuilder.Entity<Charge>(entity =>
        {
            entity.ToTable("Charges");
            entity.HasKey(e => e.ChargeId);
            entity.Property(e => e.ChargeId).ValueGeneratedOnAdd();
            
            entity.HasIndex(e => e.AllocationId).IsUnique();
            entity.Property(e => e.Amount).HasColumnType("decimal(10,2)").IsRequired();
            entity.Property(e => e.ChargedAt).HasDefaultValueSql("SYSDATETIME()");
            
            entity.HasCheckConstraint("CK_Charge_Amount",
                "[Amount] > 0");
            
            entity.HasOne(c => c.Allocation)
                .WithOne(a => a.Charge)
                .HasForeignKey<Charge>(c => c.AllocationId)
                .OnDelete(DeleteBehavior.NoAction);
        });
        
        modelBuilder.Entity<Payment>(entity =>
        {
            entity.ToTable("Payments");
            entity.HasKey(e => e.PaymentId);
            entity.Property(e => e.PaymentId).ValueGeneratedOnAdd();
            
            entity.HasIndex(e => e.ReceiptNo).IsUnique();
            entity.Property(e => e.ReceiptNo).HasMaxLength(20).IsRequired();
            entity.Property(e => e.Amount).HasColumnType("decimal(10,2)").IsRequired();
            entity.Property(e => e.PaidAt).HasDefaultValueSql("SYSDATETIME()");
            
            entity.HasCheckConstraint("CK_Payment_Amount",
                "[Amount] > 0");
            
            entity.HasOne(p => p.Charge)
                .WithMany(c => c.Payments)
                .HasForeignKey(p => p.ChargeId)
                .OnDelete(DeleteBehavior.NoAction);
                
            entity.HasOne(p => p.RecordedByUser)
                .WithMany(u => u.RecordedPayments)
                .HasForeignKey(p => p.RecordedBy)
                .OnDelete(DeleteBehavior.NoAction);
        });
        
        modelBuilder.Entity<MaintenanceRequest>(entity =>
        {
            entity.ToTable("MaintenanceRequests");
            entity.HasKey(e => e.RequestId);
            entity.Property(e => e.RequestId).ValueGeneratedOnAdd();
            
            entity.Property(e => e.Category).HasMaxLength(30).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(500).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(12)
                .HasDefaultValue("Pending").IsRequired();
            entity.Property(e => e.SubmittedAt).HasDefaultValueSql("SYSDATETIME()");
            
            entity.HasCheckConstraint("CK_MaintenanceRequest_Category",
                "[Category] IN ('Electrical', 'Plumbing', 'Furniture', 'Other')");
            entity.HasCheckConstraint("CK_MaintenanceRequest_Status",
                "[Status] IN ('Pending', 'InProgress', 'Resolved')");
            
            entity.HasOne(mr => mr.Assignment)
                .WithMany(ra => ra.MaintenanceRequests)
                .HasForeignKey(mr => mr.AssignmentId)
                .OnDelete(DeleteBehavior.NoAction);
                
            entity.HasOne(mr => mr.UpdatedByUser)
                .WithMany(u => u.UpdatedMaintenanceRequests)
                .HasForeignKey(mr => mr.UpdatedBy)
                .OnDelete(DeleteBehavior.NoAction);
        });
        
        modelBuilder.Entity<VisitorLog>(entity =>
        {
            entity.ToTable("VisitorLogs");
            entity.HasKey(e => e.VisitId);
            entity.Property(e => e.VisitId).ValueGeneratedOnAdd();
            
            entity.Property(e => e.VisitorName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.VisitorPhone).HasMaxLength(20);
            entity.Property(e => e.EntryTime).HasDefaultValueSql("SYSDATETIME()");
            
            entity.HasCheckConstraint("CK_VisitorLog_ExitTime",
                "[ExitTime] IS NULL OR [ExitTime] >= [EntryTime]");
            
            entity.HasOne(v => v.Student)
                .WithMany(s => s.VisitorLogs)
                .HasForeignKey(v => v.StudentId)
                .OnDelete(DeleteBehavior.NoAction);
                
            entity.HasOne(v => v.RecordedByUser)
                .WithMany(u => u.RecordedVisits)
                .HasForeignKey(v => v.RecordedBy)
                .OnDelete(DeleteBehavior.NoAction);
        });
        
        modelBuilder.Entity<Announcement>(entity =>
        {
            entity.ToTable("Announcements");
            entity.HasKey(e => e.AnnouncementId);
            entity.Property(e => e.AnnouncementId).ValueGeneratedOnAdd();
            
            entity.Property(e => e.Title).HasMaxLength(150).IsRequired();
            entity.Property(e => e.Message).HasMaxLength(2000).IsRequired();
            entity.Property(e => e.PublishedAt).HasDefaultValueSql("SYSDATETIME()");
            
            entity.HasOne(a => a.PostedByUser)
                .WithMany(u => u.PostedAnnouncements)
                .HasForeignKey(a => a.PostedBy)
                .OnDelete(DeleteBehavior.NoAction);
        });
    }
}
