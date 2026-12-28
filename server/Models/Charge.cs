namespace HostelManagementSystem.Models;

// Fee charged to a student for their allocation
public class Charge
{
    public int ChargeId { get; set; }
    
    public int AllocationId { get; set; }
    
    public decimal Amount { get; set; }
    
    public DateTime ChargedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual Allocation Allocation { get; set; } = null!;
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
