using Trader.Resources;

namespace Trader;


public static class Helper
{
    public static int GetRandomNumber(int low, int high)
    {
        Random random = new();

        return random.Next(low, high);
    }

    public static Ore GenerateOre()
    {
        Ore ore = new();
        ore.Quantity = Helper.GetRandomNumber(ore.QuantityLow, ore.QuantityHigh);
        ore.Price = Helper.GetRandomNumber(ore.PriceLow, ore.PriceHigh);

        return ore;
    }
    public static Weapons GenerateWeapons()
    {
        Weapons weapons = new();
        weapons.Quantity = Helper.GetRandomNumber(weapons.QuantityLow, weapons.QuantityHigh);
        weapons.Price = Helper.GetRandomNumber(weapons.PriceLow, weapons.PriceHigh);

        return weapons;
    }
    public static Medicine GenerateMedicine()
    {
        Medicine medicine = new();
        medicine.Quantity = Helper.GetRandomNumber(medicine.QuantityLow, medicine.QuantityHigh);
        medicine.Price = Helper.GetRandomNumber(medicine.PriceLow, medicine.PriceHigh);

        return medicine;
    }
    public static Fuel GenerateFuel()
    {
        Fuel fuel = new();
        fuel.Quantity = Helper.GetRandomNumber(fuel.QuantityLow, fuel.QuantityHigh);
        fuel.Price = Helper.GetRandomNumber(fuel.PriceLow, fuel.PriceHigh);

        return fuel;
    }
    public static Food GenerateFood()
    {
        Food food = new();
        food.Quantity = Helper.GetRandomNumber(food.QuantityLow, food.QuantityHigh);
        food.Price = Helper.GetRandomNumber(food.PriceLow, food.PriceHigh);

        return food;
    }
}