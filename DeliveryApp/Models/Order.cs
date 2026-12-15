namespace DeliveryApp.Models;
public class Order
{
    public int NextOrderId { get; set; } = 0;
    public int OrderId { get; set; }
    public User User { get; set; } = null!;
    public Restaurant Restaurant { get; set; } = null!;
    List<MenuItem> MenuItemList { get; set; } = null!;
    public double TotalPrice { get; set; }
    public string ScheduleId { get; set; } = string.Empty;
}
