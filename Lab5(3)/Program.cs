using System;
class Program
{
    static void Main()
    {
        Console.Write("Введите позицию пешки (например, e4): ");
        string s = Console.ReadLine().ToLower();

        char letter = s[0];
        char digit = s[1];

        Console.WriteLine("Под ударом:");

        if (letter > 'a' && digit < '8')
            Console.WriteLine((char)(letter - 1) + "" + (char)(digit + 1));

        if (letter < 'h' && digit < '8')
            Console.WriteLine((char)(letter + 1) + "" + (char)(digit + 1));
    }
}
