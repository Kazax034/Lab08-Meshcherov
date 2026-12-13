double sum = 0;
int day = 1;

while (day <= 7)
{
    Console.Write($"Введите температуру за день {day}: ");
    double temperature = double.Parse(Console.ReadLine());

    sum += temperature;
    day++;
}

double average = sum / 7;

Console.WriteLine($"Средняя температура за неделю: {average:F1}");

string correctPassword = "1234";
string password = "";
int attempts = 0;

while (attempts < 3 && password != correctPassword)
{
    Console.Write("Введите пароль: ");
    password = Console.ReadLine();

    attempts++;
}

if (password == correctPassword)
{
    Console.WriteLine("Доступ разрешён");
}
else
{
    Console.WriteLine("Доступ заблокирован");
}