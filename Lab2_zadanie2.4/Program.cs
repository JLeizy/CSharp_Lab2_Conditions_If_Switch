Console.Write("Введите любой типа данных: ");
string type = Console.ReadLine();
object? obj;
if(int.TryParse(type, out int n))
{
    obj = n;
}
else
{
    obj = type;
}
string Classify (object? obj) => obj switch
{
    int i when i > 0 => "положительное целое число",
    int i when i < 0 => "отрицательное целое число",
    int i when i == 0 => "нуль",
    string s => $"строку, длинной: {s.Length}",
    null => "null",
    _ => "другое"
};
Console.WriteLine($"Вы ввели: {Classify(obj)}");    