Console.Write("Введите номер месяца (от 1 до 12): ");
int.TryParse(Console.ReadLine(), out int num);
string season(int num) => num switch
{
    12 or 1 or 2 => "зима",
    3 or 4 or 5 => "весна",
    6 or 7 or 8 => "лето",
    9 or 10 or 11 => "осень",
    _ => "некорректность"
};
Console.WriteLine($"Ваш месяц: {season(num)}");