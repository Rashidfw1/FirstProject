

Console.WriteLine("Enter day Code:");
int dayCode = Convert.ToInt32(Console.ReadLine());

switch(dayCode)
    {
    case 1:
        Console.WriteLine("Sturday");
        break;
    case 2:
        Console.WriteLine("Sunday");
        break;
    case 3:
        Console.WriteLine("Monday");
        break;
    case 4:
        Console.WriteLine("Tuesday");
        break;
    case 5:
        Console.WriteLine("Wednesday");
        break;
    case 6:
        Console.WriteLine("Thuresday");
        break;
    case 7:
        Console.WriteLine("Friday");
        break;
    default:
        Console.WriteLine("Invalid Code!");
        break;

}