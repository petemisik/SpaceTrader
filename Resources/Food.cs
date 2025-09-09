namespace Trader.Resources;

public class Food : Resource
{
    private readonly int priceLow = 10;
    private readonly int priceHigh = 100;
    private readonly int qtyLow = 2500;
    private readonly int qtyHigh = 500000;
    private readonly string name = "Food";
    private readonly string summary = "Material used to sustain life";
    public override string Name { get => name; }
    public override string Summary { get => summary; }
    public override int Price { get => base.Price; set => base.Price = value; }
    public override int PriceLow { get => priceLow; }
    public override int PriceHigh { get => priceHigh; }
    public override int Quantity { get => base.Quantity; set => base.Quantity = value; }
    public override int QuantityLow { get => qtyLow; }
    public override int QuantityHigh { get => qtyHigh; }
}