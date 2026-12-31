using System;

public static class AdamDialogue
{
    public static string AdamListen(string input)
    {
        return input.Trim().ToLowerInvariant() switch
        {
            "hello" => "fuck you cs2 ban loser",
            "bye" => "fuck you cs2 ban loser",
            _ => "Please enter Hello or Bye."
        };
    }
}