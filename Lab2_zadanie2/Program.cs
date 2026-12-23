Console.Write("Введите номер месяца: ");
int.TryParse(Console.ReadLine(), out int num);
string Seasons(int num) => num switch
{
    12 or 1 or 2 => "Зима",
    3 or 4 or 5 => "Весна",
    6 or 7 or 8 => "Лето",
    9 or 10 or 11 => "Осень",
    _ => "некорректный номер"
};
Console.WriteLine(Seasons(num));