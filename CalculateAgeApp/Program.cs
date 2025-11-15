
Console.WriteLine("enter your name");
string name = Console.ReadLine();
Console.WriteLine("enter your surname");
string surname = Console.ReadLine();
Console.WriteLine("enter your year of birth");
DateOnly time = DateOnly.Parse(Console.ReadLine());
int age = DateOnly.FromDateTime(DateTime.Now).Year - time.Year;
string message = $"Hello, {name} {surname}. You are {age} years old.";
Console.WriteLine(message);
