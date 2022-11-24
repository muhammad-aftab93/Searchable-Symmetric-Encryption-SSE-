using SseScheme.DataOwner;
using SseScheme.UserSearch;

var repeat = "y";
while (repeat.ToLower() == "y")
{

    Console.WriteLine("Choose from the following options!");
    Console.WriteLine("1. Setup");
    Console.WriteLine("2. Keyword Search");
    Console.WriteLine("3. Add New Files");

    var choice = Console.ReadLine();
    switch (choice)
    {
        case "1":
            await new Setup().Start();
            break;
        case "2":
            await new UserSearch().Start();
            break;
        case "3":
            await new Insert().Start();
            break;
        default:
            break;
    }

    Console.WriteLine("\nDo you want to go to main menu? [y/n]");
    repeat = Console.ReadLine();
}

