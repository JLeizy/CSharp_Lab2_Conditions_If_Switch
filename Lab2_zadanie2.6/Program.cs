Console.Write("Введите желаемую операцию (+, -, *, /): ");
char.TryParse(Console.ReadLine(), out char op);

Console.Write("Введите первое число: ");
double.TryParse(Console.ReadLine(), out double a);

Console.Write("Введите второе число: ");
double.TryParse(Console.ReadLine(), out double b);

double Evaluate(char op, double a, double b) => op switch
{
    '+' => a + b,
    '-' => a - b,
    '*' => a * b,
    '/' when b == 0 => 0.0,
    '/' => a / b,
    _ => 0.0
};

Console.WriteLine($"Результат: {Evaluate(op, a, b)}");