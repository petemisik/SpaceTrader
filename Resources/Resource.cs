namespace Trader.Resources;


public abstract class Resource
{
    public virtual string Name { get; set; } = "";
    public virtual int Quantity { get; set; }
    public virtual int QuantityLow { get; set; }
    public virtual int QuantityHigh { get; set; }
    public virtual int Price { get; set; }
    public virtual int PriceLow { get; set; }
    public virtual int PriceHigh { get; set; }
    public virtual string Summary { get; set; } = "Simple summary";

}