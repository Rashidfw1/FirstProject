

Console.WriteLine("Enter the dimention of box:");

Console.WriteLine("Length:");
int length = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Width:");
int width = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Height:");
int height = Convert.ToInt32(Console.ReadLine());

double volume = length * width * height;

if (volume < 100)
    Console.WriteLine("Shipping cost is 2.5$");
else if (volume > 100 && volume < 500)
    Console.WriteLine("Shipping cost is 2.75$");
else 
    Console.WriteLine("Shipping cost is 3.2$");
