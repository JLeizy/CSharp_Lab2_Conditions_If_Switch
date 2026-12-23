Console.Write("Введите текстом день недели на аглийском: ");
string? day = Console.ReadLine();
int num(string day) => day switch
{
    "Monday" or "monday" => 1,
    "Tuesday" or "tuesday" => 2,
    "Wednesday" or "wednesday" => 3,
    "Thursday" or "thursday" => 4,
    "Friday" or "friday" => 5,
    "Saturday" or "saturday" => 6,
    "Sunday" or "sunday" => 7,
    _ => 0
 };
Console.WriteLine($"Номер дня недели: {num(day)}");