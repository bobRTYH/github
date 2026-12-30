using System;
using static AdamDialogue;
using static Logic;

public static class CashMoney
{
    public static string Cash(string input2)
    {
        return input2.Trim().ToLowerInvariant() switch
        {
            "hello" => "Hello",
            "bye" => "Bye",
            _ => "Please enter Hello or Bye."
        };
    }
}