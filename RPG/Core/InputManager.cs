namespace RPG.Core;

public static class InputHandler
{
    public static void HandleInput()
    {
        if (!Console.KeyAvailable) return;
        var key = Console.ReadKey(true);
        InterfaceManager.OnKeyPressed(key.Key, key.Modifiers);
    }
}