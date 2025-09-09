namespace Trader.Resources;

public class Weapons : Resource
{
    private readonly int priceLow = 500;
    private readonly int priceHigh = 10000;
    private readonly int qtyLow = 50;
    private readonly int qtyHigh = 25000;
    private readonly string name = "Weapons";
    private readonly string summary = "Items used to wage war or defend one's self";
    public override string Name { get => name; }
    public override string Summary { get => summary; }
    public override int Price { get => base.Price; set => base.Price = value; }
    public override int PriceLow { get => priceLow; }
    public override int PriceHigh { get => priceHigh; }
    public override int Quantity { get => base.Quantity; set => base.Quantity = value; }
    public override int QuantityLow { get => qtyLow; }
    public override int QuantityHigh { get => qtyHigh; }
}