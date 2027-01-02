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
        while (input != "Hello" && input != "Bye")
        {
            Console.WriteLine("Please enter Hello or Bye.");
            input = Console.ReadLine() ?? string.Empty;
        }
        Console.WriteLine(AdamListen(input, name));

        Console.WriteLine("What do you want to say to Cash," + name + "?");
        Console.WriteLine("Enter Hello or Bye:");
        string input2 = Console.ReadLine() ?? string.Empty;
        while (input2 != "Hello" && input2 != "Bye")
        {
            Console.WriteLine("Please enter Hello or Bye.");
            input2 = Console.ReadLine() ?? string.Empty;
        }
        Console.WriteLine(Cash(input2, name));
    }
}