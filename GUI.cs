using Trader.Resources;

namespace Trader;


public static class GUI
{
    public static void PrintItem(Resource resource)
    {
        Console.WriteLine("-----------------------------------------------");
        Console.WriteLine($"{resource.Name}{GeneratePadding(resource.Name, 10)} | Price: {resource.Price}{GeneratePadding(resource.Price.ToString(), 7)} | Quantity: {resource.Quantity}");
    }
    private static string GeneratePadding(string item, int lineLength)
    {
        string retval = "";
        int padding = lineLength - item.Length;
        for (int i = 0; i < padding; i++)
        {
            retval += " ";
        }

        return retval;
    }

    public static void SlowPrint(string item)
    {
        foreach (var letter in item)
        {
            Console.Write(letter);
            Thread.Sleep(100);
        }
        Console.WriteLine();
    }
}