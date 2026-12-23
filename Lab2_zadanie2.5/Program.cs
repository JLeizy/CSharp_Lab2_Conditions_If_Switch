Console.WriteLine("Введите координаты точек");
Console.Write("Введите x: ");
double.TryParse(Console.ReadLine(), out double x);
Console.Write("Введите y: ");
double.TryParse(Console.ReadLine(), out double y);
string oper(double x, double y) => (x, y) switch
{
    (0, 0) => "начало координат",
    (0,_) => "на оси y",
    (_, 0) => "на оси x",
    ( > 0,  > 0) => "первая четверть",
    ( < 0, > 0 ) => "вторая четверть",
    (< 0, < 0 ) => "третья четверть",
    (> 0, < 0 ) => "четвертая четверть",
    _ => "не определено"
};
Console.WriteLine($"Результат: {oper(x, y)}");