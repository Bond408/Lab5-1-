using System;
using System.Linq;
class Program
{
    static void Main()
    {
        Console.WriteLine("Введите последовательность слов (оканчивается точкой):");
        string input = Console.ReadLine()?.Trim();

        if (input.EndsWith("."))
            input = input.Substring(0, input.Length - 1);

        string[] words = input.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        string lastWord = words.Last();

        int minLength = words.Min(w => w.Length);

        var result = words
            .Where(w => w.Length == minLength && w != lastWord)
            .ToArray();

        if (result.Length == 0)
            Console.WriteLine("Нет слов, удовлетворяющих условию.");
        else
            Console.WriteLine("Результат: " + string.Join(" ", result));
    }
}
