using System;
using static Logic;
public static class AdamDialogue
{
    public static string AdamListen(string input, string name)
    {
        return input.Trim().ToLowerInvariant() switch
        {
            "hello" => "Adam says: Hello, " + name + "!",
            "bye" => "Adam says: Goodbye, " + name + "!",
        };
    }

}