namespace ChaosForge.EtcdProvider.Demo.Options;

public class PricingOptions
{
    public string Currency { get; set; } = "USD";
    public decimal BasePrice { get; set; }
    public decimal DiscountPercent { get; set; }
}
