namespace Trader;


public class Player
{
    private readonly Dictionary<string, int> hull;
    public int Money { get; set; }
    public Dictionary<string, int> Hull { get => hull; }
    public Player()
    {
        hull = [];
        Money = 20000;
    }

    public void AddToHull(string key, int amount)
    {

        if (hull.TryGetValue(key, out int currentValue))
        {
            hull[key] = currentValue + amount;
        }
        else
        {
            hull.Add(key, amount);
        }
    }

    public void RemoveFromHull(string key, int amount)
    {
        if (hull[key] > amount)
        {
            int remainder = hull[key] - amount;
            hull[key] = remainder;
        }
        else
        {
            hull.Remove(key);
        }
    }
}