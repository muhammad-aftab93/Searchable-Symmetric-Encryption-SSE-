using SseScheme.DataOwner;
using SseScheme.UserSearch;

Console.WriteLine("Choose from the following options!");
Console.WriteLine("1. Setup");
Console.WriteLine("2. Keyword Search");

var choice = Console.ReadLine();
switch (choice)
{
    case "1":
        await new Setup().Start();
        break;
    case "2":
        await new UserSearch().Start();
        break;
    default:
        break;
}
