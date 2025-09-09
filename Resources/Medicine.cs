namespace Trader.Resources;

public class Medicine : Resource
{
    private readonly int priceLow = 100;
    private readonly int priceHigh = 2500;
    private readonly int qtyLow = 0;
    private readonly int qtyHigh = 12500;
    private readonly string name = "Medicine";
    private readonly string summary = "Used to treat disease and infection";
    public override string Name { get => name; }
    public override string Summary { get => summary; }
    public override int Price { get => base.Price; set => base.Price = value; }
    public override int PriceLow { get => priceLow; }
    public override int PriceHigh { get => priceHigh; }
    public override int Quantity { get => base.Quantity; set => base.Quantity = value; }
    public override int QuantityLow { get => qtyLow; }
    public override int QuantityHigh { get => qtyHigh; }
}