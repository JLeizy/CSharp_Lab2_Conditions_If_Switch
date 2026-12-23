Console.Write("Введите желаемую операцию (+, -, *, /): ");
string op = Console.ReadLine();

Console.Write("Введите первое число: ");
double.TryParse(Console.ReadLine(), out double a);

Console.Write("Введите второе число: ");
double.TryParse(Console.ReadLine(), out double b);

double rashet(double x, double y, string oper) => oper switch
{
    "+" => x + y,
    "-" => x - y,
    "*" => x * y,
    "/" => x / y,   
    _ => 0.0
};

double rez = rashet(a, b, op);
Console.WriteLine($"Результат: {rez}");