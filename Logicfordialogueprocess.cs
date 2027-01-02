using System;
using static AdamDialogue;
using static CashMoney;

class Logic
{
    static void Main()
    {
        Console.WriteLine("Write your name:");
        string name = Console.ReadLine() ?? string.Empty;
        Console.WriteLine("What do you want to say to Adam," + name + "?");
        Console.WriteLine("Enter Hello or Bye:");
        string input = Console.ReadLine() ?? string.Empty;
        while (!string.Equals(input?.Trim(), "Hello", StringComparison.OrdinalIgnoreCase)
       && !string.Equals(input?.Trim(), "Bye", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Please enter Hello or Bye.");
            input = Console.ReadLine() ?? string.Empty;
        }
        Console.WriteLine(AdamListen(input, name));

        Console.WriteLine("What do you want to say to Cash," + name + "?");
        Console.WriteLine("Enter Hello or Bye:");
        string input2 = Console.ReadLine() ?? string.Empty;
        while (!string.Equals(input2?.Trim(), "Hello", StringComparison.OrdinalIgnoreCase)
       && !string.Equals(input2?.Trim(), "Bye", StringComparison.OrdinalIgnoreCase))    
         {
            Console.WriteLine("Please enter Hello or Bye.");
            input2 = Console.ReadLine() ?? string.Empty;
        }
        Console.WriteLine(Cash(input2, name));
    }
}