
Console.WriteLine("Enter Your Favorite Number between 1 to 100:");
int favNum = Convert.ToInt32(Console.ReadLine());

if (favNum == 99)
    Console.WriteLine("Realy!!!," + favNum + " is my favorite Number!"); //Concatination
else
    Console.WriteLine($"{favNum}, Nice Number");  //string interpolication


