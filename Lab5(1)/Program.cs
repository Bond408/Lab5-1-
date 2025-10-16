using System;
class Program
{
    static void Main()
    {
        Console.Write("Введите слово: ");
        string word = Console.ReadLine();

        string result = ProcessWord(word);
        Console.WriteLine("Результат: " + result);
    }

    static string ProcessWord(string word)
    {

        if (word.Length % 2 != 0)
        {
            int middleIndex = word.Length / 2;
            char middleChar = word[middleIndex];

            return word.Insert(middleIndex, middleChar.ToString());
        }

        return word;
    }
}