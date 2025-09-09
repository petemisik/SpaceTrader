namespace Trader.Resources;


public class Ore : Resource
{
    private readonly int priceLow = 10;
    private readonly int priceHigh = 100;
    private readonly int qtyLow = 1;
    private readonly int qtyHigh = 2500;
    private readonly string name = "Ore";
    private readonly string summary = "Simple ore used to produce ship material";
    public override string Name { get => name; }
    public override string Summary { get => summary; }
    public override int Price { get => base.Price; set => base.Price = value; }
    public override int PriceLow { get => priceLow; }
    public override int PriceHigh { get => priceHigh; }
    public override int Quantity { get => base.Quantity; set => base.Quantity = value; }
    public override int QuantityLow { get => qtyLow; }
    public override int QuantityHigh { get => qtyHigh; }
    
}