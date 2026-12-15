namespace DeliveryApp.Models;
public class Restaurant
{
    public int nextRestaurantId { get; set; } = 0;
    public int restaurantId { get; set;}

    public string restaurantName { get; set; } = string.Empty;
    public string location { get; set; } = string.Empty ;

    List<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
}
