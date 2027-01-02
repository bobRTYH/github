using System;
using static Logic;
public static class AdamDialogue
{
    public static string AdamListen(string input, string name)
    {
        if (input != "Hello" && input != "Bye")
        {
            Console.WriteLine("Please enter Hello or Bye.");
        }

        return input.Trim().ToLowerInvariant() switch
        {
            "hello" => "Hello, " + name + "!",
            "bye" => "Goodbye, " + name + "!",
        };
    }

}