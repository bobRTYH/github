using System;
using static AdamDialogue;
using static Logic;

public static class CashMoney
{
    public static string Cash(string input2, string name)
    {
        return input2.Trim().ToLowerInvariant() switch
        {
            "hello" => "Hello, " + name + "!",
            "bye" => "Goodbye, " + name + "!",
            _ => "Please enter Hello or Bye."
        };
    }
}