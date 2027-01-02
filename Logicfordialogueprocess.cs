using System;
using static AdamDialogue;
using static CashMoney;

class Logic
{
    static void Main()
    {
        Console.WriteLine("Write your name:");
        string name = Console.ReadLine() ?? string.Empty;
        Console.WriteLine("What does Adam say," + name + "?");
        Console.WriteLine("Enter Hello or Bye:");
        string input = Console.ReadLine() ?? string.Empty;
        Console.WriteLine(AdamListen(input, name));

        Console.WriteLine("What does Cash say?");
        Console.WriteLine("Enter Hello or Bye:");
        string input2 = Console.ReadLine() ?? string.Empty;
        Console.WriteLine(Cash(input2, name));
    }
}