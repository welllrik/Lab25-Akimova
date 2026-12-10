using System.Collections.Generic;


int sum = 5 + 8;
double average = (double)sum / 2;
Console.WriteLine($"Сумма: {sum}, среднее: {average}");


try
{
    Console.Write("Введите целое число: ");
    int number = int.Parse(Console.ReadLine() ?? "");
    Console.WriteLine($"Число: {number}");
}
catch (FormatException)
{
    Console.WriteLine("Ошибка: введите целое число");
}

Console.WriteLine("Программа продолжает работу");


try
{
    Console.Write("Делимое: ");
    int first = int.Parse(Console.ReadLine() ?? "");

    Console.Write("Делитель: ");
    int second = int.Parse(Console.ReadLine() ?? "");

    int result = first / second;
    Console.WriteLine($"Результат: {result}");
}
catch (FormatException)
{
    Console.WriteLine("Ошибка: введите целое число");
}
catch (OverflowException)
{
    Console.WriteLine("Ошибка: число или результат вне диапазона int");
}
catch (DivideByZeroException)
{
    Console.WriteLine("Ошибка: деление на ноль");
}


List<int> testScores = new List<int>();

try
{
    AddScore(testScores, 80);
    AddScore(testScores, -5);
    AddScore(testScores, 90);
}
catch (ArgumentOutOfRangeException)
{
    Console.WriteLine("Ошибка: результат должен быть от 0 до 100");
}

Console.WriteLine($"Сохранено результатов: {testScores.Count}");


try
{
    Console.Write("Введите целое число: ");
    int checkedNumber = int.Parse(Console.ReadLine() ?? "");
    Console.WriteLine($"Число: {checkedNumber}");
}
catch (FormatException)
{
    Console.WriteLine("Ошибка: введите целое число");
}
catch (OverflowException)
{
    Console.WriteLine("Ошибка: число вне диапазона int");
}
finally
{
    Console.WriteLine("Попытка ввода завершена");
}


Console.Write("Введите целое число: ");
string input = Console.ReadLine() ?? "";

if (int.TryParse(input, out int parsedNumber))
{
    Console.WriteLine($"Число: {parsedNumber}");
}
else
{
    Console.WriteLine("Не удалось прочитать целое число");
}


int count = ReadCount();
Console.WriteLine($"Принято количество: {count}");

void AddScore(List<int> scores, int score)
{
    if (score < 0 || score > 100)
    {
        throw new ArgumentOutOfRangeException(
            nameof(score), "Результат должен быть от 0 до 100");
    }

    scores.Add(score);
}

int ReadCount()
{
    while (true)
    {
        Console.Write("Сколько результатов сохранить (0–10): ");
        string readInput = Console.ReadLine() ?? "";

        if (int.TryParse(readInput, out int readCount) && readCount >= 0 && readCount <= 10)
        {
            return readCount;
        }

        Console.WriteLine("Введите целое число от 0 до 10");
    }
}

