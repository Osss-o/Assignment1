// See https://aka.ms/new-console-template for more information
Console.WriteLine("enter input");

var DayNum = Convert.ToInt32(Console.ReadLine());


if ((DayNum > 7) || (DayNum <= 0))
{
    Console.WriteLine("InvalidNo");

}
else if (DayNum == 1)
{
    Console.WriteLine("Saturday");
}
else if (DayNum == 2)
{
    Console.WriteLine("Sunday");
}
else if (DayNum == 3)
{
    Console.WriteLine("Monday");
}
else if (DayNum == 4)
{
    Console.WriteLine("Tuesday");
}
else if (DayNum == 5)
{
    Console.WriteLine("Wednesday");
}
else if (DayNum == 6)
{
    Console.WriteLine("Thursday");
}
else if(DayNum==7)
{
    Console.WriteLine("Friday");
}
else 
{
    Console.WriteLine("InvalidNo");
}