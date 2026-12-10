using System.Collections.Generic;

int count = ReadIntInRange("Сколько результатов сохранить (0–10): ", 0, 10);

List<int> scores = new List<int>();
int errors = 0;

while (scores.Count < count)
{
    try
    {
        Console.Write($"Результат {scores.Count + 1}: ");
        int score = int.Parse(Console.ReadLine() ?? "");
        AddScore(scores, score);
        Console.WriteLine("Результат сохранён");
    }
    catch (FormatException)
    {
        errors++;
        Console.WriteLine("Ошибка: введите целое число");
    }
    catch (OverflowException)
    {
        errors++;
        Console.WriteLine("Ошибка: число вне диапазона int");
    }
    catch (ArgumentOutOfRangeException)
    {
        errors++;
        Console.WriteLine("Ошибка: результат должен быть от 0 до 100");
    }
    finally
    {
        Console.WriteLine("Попытка ввода завершена");
    }
}

int sum = SumScores(scores);

Console.WriteLine();
Console.WriteLine(">>> Итоги ввода <<<");
Console.WriteLine();
Console.WriteLine($"Сохранено результатов: {scores.Count}");
Console.WriteLine($"Ошибок ввода результатов: {errors}");

if (scores.Count == 0)
{
    Console.WriteLine("Список пуст");
    Console.WriteLine("Сумма: 0");
    Console.WriteLine("Среднее не вычисляется: список пуст");
}
else
{
    Console.WriteLine("Результаты:");
    for (int i = 0; i < scores.Count; i++)
    {
        Console.WriteLine($"{i}: {scores[i]}");
    }
    Console.WriteLine($"Сумма: {sum}");
    Console.WriteLine($"Среднее: {(double)sum / scores.Count}");
}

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
        string input = Console.ReadLine() ?? "";

        if (int.TryParse(input, out int value) && value >= 0 && value <= 10)
        {
            return value;
        }

        Console.WriteLine("Введите целое число от 0 до 10");
    }
}

int SumScores(List<int> scores)
{
    int sum = 0;

    foreach (int score in scores)
    {
        sum += score;
    }

    return sum;
}


int ReadIntInRange(string prompt, int min, int max)
{
    if (min > max)
    {
        throw new ArgumentException("Минимум не может быть больше максимума");
    }

    while (true)
    {
        Console.Write(prompt);
        string input = Console.ReadLine() ?? "";

        if (int.TryParse(input, out int value) && value >= min && value <= max)
        {
            return value;
        }

        Console.WriteLine($"Введите целое число от {min} до {max}");
    }
}
