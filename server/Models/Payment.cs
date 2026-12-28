namespace HostelManagementSystem.Models;

// Payment received against a charge
public class Payment
{
    public int PaymentId { get; set; }
    
    public int ChargeId { get; set; }
    
    public string ReceiptNo { get; set; } = string.Empty;
    
    public decimal Amount { get; set; }
    
    public DateTime PaidAt { get; set; } = DateTime.UtcNow;
    
    public int RecordedBy { get; set; }
    
    // Navigation properties
    public virtual Charge Charge { get; set; } = null!;
    public virtual AppUser RecordedByUser { get; set; } = null!;
}
