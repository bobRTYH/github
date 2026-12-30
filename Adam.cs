using System;

public static class AdamDialogue
{
    public static string AdamListen(string input)
    {
        return input.Trim().ToLowerInvariant() switch
        {
            "hello" => "Hello",
            "bye" => "Bye",
            _ => "Please enter Hello or Bye."
        };
    }
}