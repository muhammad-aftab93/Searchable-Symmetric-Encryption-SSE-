using SseScheme;

Console.WriteLine("Choose from the following options!");
Console.WriteLine("1. Setup");

var choice = Console.ReadLine();
if(choice == "1") {
    await new Setup().Start();
}