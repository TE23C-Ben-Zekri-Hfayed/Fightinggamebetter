using System.IO.Compression;
using System.Runtime.InteropServices.Marshalling;

int p1Hp = 100;
int p2Hp = 100;

string p1Name = "Michael";
string p2Name = "john";

Console.WriteLine($"{p1Name} vs {p2Name} - Fight!");

Console.WriteLine($"{p1Name} HP: {p1Hp}");
Console.WriteLine($"{p2Name} HP: {p2Hp}");

Console.ReadLine();

bool p1Turn = true;

while (p1Hp > 0 && p2Hp > 0)
{
    Random rand = new Random();
    int attack = rand.Next(5, 21);

    if (p1Turn)
    {
        p2Hp -= attack;
        if (p2Hp < 0) p2Hp = 0;
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"{p1Name} attacks {p2Name} for {attack} damage.");
        Console.ResetColor();
    }
    else
    {
        p1Hp -= attack;
        if (p1Hp < 0) p1Hp = 0;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"{p2Name} attacks {p1Name} for {attack} damage.");
        Console.ResetColor();
    }

    Console.WriteLine($"{p1Name} HP: {p1Hp}");
    Console.WriteLine($"{p2Name} HP: {p2Hp}");

    Console.ReadLine();

    if (p1Hp == 0 || p2Hp == 0)
    {
        if (p1Hp == 0 && p2Hp == 0)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("It's a draw!");
            Console.ResetColor();
        }
        else if (p1Hp == 0)
        {
            Console.WriteLine($"{p2Name} wins!");
        }
        else
        {
            Console.WriteLine($"{p1Name} wins!");
        }
        Console.ReadLine();
        break;
    }

    p1Turn = !p1Turn;

}