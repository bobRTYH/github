using System;
using static AdamDialogue;
using static Logic;

public static class CashMoney
{
    public static string Cash(string input2)
    {
        return input2.Trim().ToLowerInvariant() switch
        {
            "hello" => "fuck you cs2 ban loser",
            "bye" => "fuck you cs2 ban loser",
            _ => "Please enter Hello or Bye."
        };
    }
}