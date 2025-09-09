namespace Trader.Resources;

public class Fuel : Resource
{
    private readonly int priceLow = 5;
    private readonly int priceHigh = 5000;
    private readonly int qtyLow = 100;
    private readonly int qtyHigh = 100000;
    private readonly string name = "Fuel";
    private readonly string summary = "Material used to power ships.";
    public override string Name { get => name; }
    public override string Summary { get => summary; }
    public override int Price { get => base.Price; set => base.Price = value; }
    public override int PriceLow { get => priceLow; }
    public override int PriceHigh { get => priceHigh; }
    public override int Quantity { get => base.Quantity; set => base.Quantity = value; }
    public override int QuantityLow { get => qtyLow; }
    public override int QuantityHigh { get => qtyHigh; }
}