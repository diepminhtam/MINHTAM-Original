using MINHTAM_Original.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace MINHTAM_Original.Models.Entities;

public class OrderStatusHistory
{
    [Key]
    public int HistoryId { get; set; }
    public int OrderId { get; set; }
    public OrderStatus OldStatus { get; set; }
    public OrderStatus NewStatus { get; set; }
    public string? Note { get; set; }
    public DateTime ChangedDate { get; set; } = DateTime.Now;
    public int? ChangedByUserId { get; set; }

    // Navigation properties
    public virtual Order Order { get; set; } = null!;
    public virtual User? ChangedByUser { get; set; }
}
