namespace Trader;


public class GameManager
{
    private GameStates currentState;
    private bool running = true;
    private readonly Player player;
    public GameManager()
    {
        currentState = GameStates.INTRO;
        player = new();
    }

    public void Run()
    {
        while (running)
        {
            switch (currentState)
            {
                case GameStates.INTRO:
                    PrintIntro();
                    break;

                case GameStates.RUNNING:
                    Game game = new(player);
                    string userInput = Input.HandlerUserInput("Would you like to play another round?");
                    if (userInput == "n" || userInput == "no")
                    {
                        currentState = GameStates.COMPLETE;
                    }
                    break;

                case GameStates.COMPLETE:
                    PrintOutro();
                    running = false;
                    break;
            }
        }
    }

    private void PrintIntro()
    {
        string introLine1 = "Welcome to the life of a space trader.  I'm giving you 20,000 credits to";
        string introLine2 = "create your own little empire.  How much wealth can you amass in 30 days?";
        string introLine3 = "Moving from place to place will cost you 1 day, so be wise with your time.";

        GUI.SlowPrint(introLine1);
        GUI.SlowPrint(introLine2);
        GUI.SlowPrint(introLine3);

        string _ = Input.HandlerUserInput("Press Enter to continue");
        currentState = GameStates.RUNNING;

    }

    private static void PrintOutro()
    {
        string outroLine1 = "Thank you for using my software";
        GUI.SlowPrint(outroLine1);
    }
}