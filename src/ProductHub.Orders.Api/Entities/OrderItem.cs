namespace ProductHub.Orders.Api.Entities;

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }

    public int ProductId { get; set; }                 // a reference by id only
    public string ProductName { get; set; } = string.Empty;   // snapshot
    public decimal UnitPrice { get; set; }                    // snapshot
    public int Quantity { get; set; }
}