using System;
using static Logic;
public static class AdamDialogue
{
    public static string AdamListen(string input, string name)
    {
        return input.Trim().ToLowerInvariant() switch
        {
        "hello" => "Hello, " + name + "!",
            "bye" => "Goodbye, " + name + "!",
            _ => "Please enter Hello or Bye."
        };
    }
}