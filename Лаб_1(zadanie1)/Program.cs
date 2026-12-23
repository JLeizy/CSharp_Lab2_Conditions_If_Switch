Console.WriteLine("Введите координаты точек, для проверки попадает ли она в заданный промежутов");
Console.Write("Введите x:");
double.TryParse(Console.ReadLine(), out double x);
Console.Write("Введите y:");
double.TryParse(Console.ReadLine(), out double y);
double y_par = -Math.Pow(x, 2) + 2;
if(x >= 0 && y >= 0)
{
    if(y <= y_par)
    {
        Console.WriteLine("Попадает");
    }
    else
    {
        Console.WriteLine("Не попадает");
    }
}
else if(x <= 0 && y >= 0)
{
    if(y <= y_par)
    {
        Console.WriteLine("Попадает");
    }
    else
    {
        Console.WriteLine("Не попадает");
    }
}
else
{
    Console.WriteLine("Не попадает");
}
