using ChaosForge.EnumContractMapper.Demo.Enums;

namespace ChaosForge.EnumContractMapper.Demo.Entities;

public class Order
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public OrderStatus Status { get; set; }
    public Priority Priority { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
