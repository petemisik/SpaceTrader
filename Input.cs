namespace Trader;



public static class Input
{
    public static string HandlerUserInput(string message)
    {
        Console.WriteLine(message);

        string retval = Console.ReadLine()!;
        if (retval == string.Empty)
        {
            retval = "0";
            return retval;
        }
        else
        {
            return retval.ToLower();
        }
    }
}