// Console.WriteLine("------------------------------");
// Console.WriteLine("|       x       |       y     |");
// Console.WriteLine("------------------------------");
// for(double x = 1; x <= 3; x += 0.2)
// {
//     double y = Math.Abs(Math.Exp(x) - 2) - Math.Pow(x, 2);
//     Console.WriteLine($"|{x,9:F2}{"",6}|{y,10:F2}{"",3}|");
// }
// Console.WriteLine("------------------------------");


Console.WriteLine("------------------------------");
Console.WriteLine("|       x       |       y     |");
Console.WriteLine("------------------------------");
for(double x = -1; x <= 3; x += 0.2)
{
    double y;
    if (x > 1.5)
        y = x;
    else if (x >= 0 && x <= 1.5)
        y = 2 * Math.Pow(x, 2) * Math.Sqrt(Math.Abs(Math.Cos(2 * x)));
    else
        y = Math.Exp(-Math.Cos(3 * x));
    Console.WriteLine($"|{x,9:F2}{"",6}|{y,10:F2}{"",3}|");
}
Console.WriteLine("------------------------------");