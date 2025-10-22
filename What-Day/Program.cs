using System.Buffers;

Console.WriteLine("What day is it: ");
Console.WriteLine("1) Monday");
Console.WriteLine("2) Tuesday");
Console.WriteLine("3) Wednesday");
Console.WriteLine("4) Thursday");
Console.WriteLine("5) Friday");
Console.WriteLine("6) Saturday");
Console.WriteLine("7) Sunday");

Console.WriteLine();

Console.Write(">> ");
string day = Console.ReadLine();

Console.WriteLine();

string reaction;

switch (day)
{
    case "1":
        reaction = "Aack! I hate Mondays!";
        break;
    case "2":
        reaction = "It's Tuesday!";
        break;
    case "3":
        reaction = "Hump Daaaay!";
        break;
    case "4":
        reaction = "It's Thursday!";
        break;
    case "5":
        reaction = "TGIF!";
        break;
    case "6":
        reaction = "It's the weekend!";
        break;
    case "7":
        reaction = "It's the weekend!";
        break;
    default:
        reaction = "That's not a day!";
        break;
}

Console.WriteLine();

Console.WriteLine(reaction);