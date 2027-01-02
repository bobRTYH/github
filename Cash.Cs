using System;
using static AdamDialogue;
using static Logic;

public static class CashMoney
{
    public static string Cash(string input2, string name)
    {
        return input2.Trim().ToLowerInvariant() switch
        {
            "hello" => "Cash says: Hello, " + name + "!",
            "bye" => "Cash says: Goodbye, " + name + "!",
            _ => "Please enter Hello or Bye."
        };
    }
}