using System;
using static AdamDialogue;
using static CashMoney;

class Logic
{
    static void Main()
    {
        Console.WriteLine("What does Adam say?");
        Console.WriteLine("Enter Hello or Bye:");
        string input = Console.ReadLine() ?? string.Empty;
        Console.WriteLine(AdamListen(input));

          Console.WriteLine("What does Cash say?");
        Console.WriteLine("Enter Hello or Bye:");
        string input2 = Console.ReadLine() ?? string.Empty;
        Console.WriteLine(Cash(input));
    }
}