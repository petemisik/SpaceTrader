using Trader.Resources;
using System.Collections.Generic;

namespace Trader;


public class Game
{
    private Player player;
    private int numberOfDays = 30;
    private readonly string menuPrompt = "Enter buy, sell, quit or leave";
    public Game(Player player)
    {
        this.player = player;
        StartGame();
    }


    private void StartGame()
    {
        Ore ore = Helper.GenerateOre();
        Food food = Helper.GenerateFood();
        Fuel fuel = Helper.GenerateFuel();
        Medicine medicine = Helper.GenerateMedicine();
        Weapons weapons = Helper.GenerateWeapons();
        List<Resource> resources = [ore, food, fuel, medicine, weapons];
        
        while (numberOfDays > 0)
        {
            Console.Clear();

            Console.WriteLine($"Credits: {player.Money} | Number of Days remaining: {numberOfDays}");
            Console.WriteLine("Hull: ");
            foreach (var item in player.Hull)
            {
                Console.Write($"{item.Key}: {item.Value}, |");
            }

            Console.WriteLine();
            GUI.PrintItem(ore);
            GUI.PrintItem(food);
            GUI.PrintItem(fuel);
            GUI.PrintItem(medicine);
            GUI.PrintItem(weapons);


            string userInput = Input.HandlerUserInput(menuPrompt);
            if (userInput == "quit")
            {
                numberOfDays = -1;
            }
            else if (userInput == "buy")
            {
                Resource item = SelectItem(resources, true);
                player = BuyItem(item, player);
            }
            else if (userInput == "leave")
            {
                numberOfDays--;

                if (numberOfDays > 0)
                {
                    Console.WriteLine("Flying to new location");
                    ore = Helper.GenerateOre();
                    food = Helper.GenerateFood();
                    fuel = Helper.GenerateFuel();
                    medicine = Helper.GenerateMedicine();
                    weapons = Helper.GenerateWeapons();
                    resources = [ore, food, fuel, medicine, weapons];
                }
            }

            else if (userInput == "sell")
            {
                Resource item = SelectItem(resources, false);
                player = SellItem(item, player);

            }
        }
    }


    private static Resource SelectItem(List<Resource> resources, bool buy)
    {
        Ore ore = new();
        Weapons weapons = new();
        Medicine medicine = new();
        Fuel fuel = new();
        Food food = new();
        string option = buy ? "buy" : "sell";
        string selection = Input.HandlerUserInput($"Which item would you like to {option}?");
        return selection switch
        {
            "ore" => resources.First(r => r.Name == ore.Name),
            "weapons" => resources.First(r => r.Name == weapons.Name),
            "medicine" => resources.First(r => r.Name == medicine.Name),
            "fuel" => resources.First(r => r.Name == fuel.Name),
            "food" => resources.First(r => r.Name == food.Name),
            _ => ore,
        };
    }

    private static Player SellItem(Resource resource, Player player)
    {
        string sQty = Input.HandlerUserInput($"How many {resource.Name} would you like to sell");
        int qty = Int32.Parse(sQty);
        foreach (var item in player.Hull)
        {
            if (item.Key == resource.Name)
            {
                if (qty <= player.Hull[resource.Name])
                {
                    player.RemoveFromHull(resource.Name, qty);
                    Console.WriteLine($"{resource.Name} : {qty} removed from hull");
                    resource.Quantity += qty;
                    player.Money += qty * resource.Price;
                    return player;
                }
                else
                {
                    Console.WriteLine($"You don't have enough {resource.Name}");
                    return player;
                }
            }
        }
        Console.WriteLine("You don't have that item in  your hull");
        return player;
    }

    private static Player BuyItem(Resource resource, Player player)
    {

        string sQty = Input.HandlerUserInput($"How many {resource.Name} would you like to buy? Enter max to spend everything");
        if (sQty == "max")
        {
            int max = player.Money / resource.Price;
            if (max > resource.Quantity)
            {
                max = resource.Quantity;
            }
            player.AddToHull(resource.Name, max);
            Console.WriteLine($"{resource.Name} : {max} added to hull");
            resource.Quantity -= max;
            player.Money -= max * resource.Price;
        }
        else
        {
            int qty = Int32.Parse(sQty);
            if (qty * resource.Price <= player.Money)
            {
                player.AddToHull(resource.Name, qty);
                Console.WriteLine($"{resource.Name} : {qty} added to hull");
                resource.Quantity -= qty;
                player.Money -= resource.Price * qty;
            }
            else
            {
                Console.WriteLine("You don't have enough money");
            }
        }

        return player;
    }
}