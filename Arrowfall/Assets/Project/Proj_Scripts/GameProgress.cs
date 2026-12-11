

public static class GameProgress
{
    public static int rubies = 0;             // how many rubies the player has
    public static bool hasKey = false;        // has the player found the prison key?
    public static bool arrowUpgraded = false; // has the player found the big crystal?

    public static void Reset()
    {
        rubies = 0;
        hasKey = false;
        arrowUpgraded = false;
    }
}