using System;
using System.Collections.Generic;
using System.Text;

//// Завдання 1
//namespace ArrayDelegates;

//class Program
//{
//    public delegate bool ArrayFilterDelegate(int number);

//    static void Main()
//    {
//        Console.InputEncoding = Encoding.UTF8;
//        Console.OutputEncoding = Encoding.UTF8;

//        Console.ForegroundColor = ConsoleColor.Cyan;
//        Console.WriteLine(">>> Hello, World! Робота з делегатами та масивами\n");
//        Console.ResetColor();

//        int[] array = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 13, 17, 21, 34, 55, 89, 100 };

//        PrintColoredResult("Початковий масив: ", array, ConsoleColor.Gray);
//        Console.WriteLine();

//        int[] evenNumbers = GetEvenNumbers(array);
//        PrintColoredResult("Вивід парних чисел: ", evenNumbers, ConsoleColor.Green);

//        int[] oddNumbers = GetOddNumbers(array);
//        PrintColoredResult("Вивід непарних чисел: ", oddNumbers, ConsoleColor.Yellow);

//        int[] primeNumbers = GetPrimeNumbers(array);
//        PrintColoredResult("Вивід простих чисел: ", primeNumbers, ConsoleColor.Magenta);

//        int[] fibonacciNumbers = GetFibonacciNumbers(array);
//        PrintColoredResult("Вивід чисел Фібоначчі: ", fibonacciNumbers, ConsoleColor.Blue);
//    }

//    // Допоміжний метод для кольорового виводу
//    public static void PrintColoredResult(string title, int[] numbers, ConsoleColor color)
//    {
//        Console.Write(title); // Заголовок залишається білим
//        Console.ForegroundColor = color; // Встановлюємо колір для чисел
//        Console.WriteLine(string.Join(", ", numbers));
//        Console.ResetColor(); // Обов'язково скидаємо колір до стандартного
//    }

//    public static int[] FilterArray(int[] array, ArrayFilterDelegate filter)
//    {
//        List<int> result = new List<int>();
//        foreach (int item in array)
//        {
//            if (filter(item))
//            {
//                result.Add(item);
//            }
//        }
//        return result.ToArray();
//    }

//    public static int[] GetEvenNumbers(int[] array) => FilterArray(array, n => n % 2 == 0);
//    public static int[] GetOddNumbers(int[] array) => FilterArray(array, n => n % 2 != 0);
//    public static int[] GetPrimeNumbers(int[] array) => FilterArray(array, IsPrime);

//    private static bool IsPrime(int number)
//    {
//        if (number < 2) return false;
//        for (int i = 2; i * i <= number; i++)
//        {
//            if (number % i == 0) return false;
//        }
//        return true;
//    }

//    public static int[] GetFibonacciNumbers(int[] array) => FilterArray(array, IsFibonacci);

//    private static bool IsFibonacci(int number)
//    {
//        if (number < 0) return false;
//        int a = 0, b = 1;
//        while (b < number)
//        {
//            int temp = b;
//            b = a + b;
//            a = temp;
//        }
//        return b == number || number == 0;
//    }
//}

//// Завдання 2

//namespace DateTimeDelegates;

//class Program
//{
//    public static void Main(string[] args)
//    {
//        Console.InputEncoding = Encoding.UTF8;
//        Console.OutputEncoding = Encoding.UTF8;

//        Console.WriteLine(">>> Hello, World! " +
//            "Делегати Action / Func / Predicate");
//        Console.WriteLine();
//        // Використання делегата Action - метод, який не
//        // повертає значення і приймає параметри
//        Action showTime = ShowCurrentTime;
//        Action showDate = ShowCurrentDate;
//        Action showDayOfWeek = ShowCurrentDayOfWeek;

//        // multicast Action — як OnCarDisplay += 
//        Action showAllInfo = showTime;
//        showAllInfo += showDate;
//        showAllInfo += showDayOfWeek;

//        Console.WriteLine("Поточна інформація про час: ");
//        showAllInfo.Invoke();

//        // Використання делегата Func - метод, який
//        // повертає значення
//        // Func<double,double,double> — метод, який приймає два
//        // параметри типу double і повертає значення типу double
//        int baseT = 3;
//        int height = 4;

//        Func<double, double, double> triangleArea = CalcTriangleArea;

//        int width = 5;
//        int heightR = 6;

//        Func<double, double, double> rectangleArea = CalcRectangleArea;

//        Console.WriteLine();
//        Console.WriteLine("Площа трикутника зі сторонами 3 і 4: " +
//            $"{triangleArea(3, 4)}");
//        Console.WriteLine("Площа прямокутника зі сторонами 5 і 6: " +
//            $"{rectangleArea(5, 6)}");

//        // Використання делегата Predicate - метод, який повертає
//        // булеве значення

//        Predicate<double> isPositive = IsPositive;
//        Console.WriteLine();
//        Console.WriteLine("Перевірка даних ->");
//        Console.WriteLine($"Число 5 додатне: {isPositive(5)}");
//        Console.WriteLine($"Число -3 додатне: {isPositive(-3)}");
//    }
//    // Метод для відображення поточного часу
//    public static void ShowCurrentTime()
//    {
//        Console.WriteLine($"Поточний час: " +
//            $"{DateTime.Now.ToString("HH:mm:ss")}");
//    }
//    // Метод для відображення поточної дати
//    public static void ShowCurrentDate()
//    {
//        Console.WriteLine($"Поточна дата: " +
//            $"{DateTime.Now.ToString("dd-MM-yyyy")}");
//    }
//    // Метод для відображення дня тижня
//    public static void ShowCurrentDayOfWeek()
//    {
//        Console.WriteLine($"День тижня: " +
//            $"{DateTime.Now.DayOfWeek}");
//    }

//    // Func-методи
//    // Метод для обчислення площі трикутника
//    public static double CalcTriangleArea(double baseT, 
//        double height) => 0.5 * baseT * height;

//    // Метод для обчислення площі прямокутника
//    public static double CalcRectangleArea(double width, 
//        double height) => width * height;

//    // Predicate-метод
//    public static bool IsPositive(double value) => value > 0;
//}

// Завдання 3

// Завдання 4

namespace StringDelegates;

class Program
{
    public static void Main(string[] args)
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine(">>> Hello, World! Делегати для обробки рядків");
        Console.WriteLine();

        Console.Write("Введіть рядок для обробки: ");
        string text = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(text))
        {
            Console.WriteLine("Рядок порожній або " +
                "містить лише пробіли.");
            return;
        }
        // Використання делегата Func для обробки рядка
        Func<string, int> countVowels = CountVowels;
        Func<string, int> countConsonants = CountConsonants;
        Func<string, int> countlength = CountLength;

        Console.WriteLine();
        Console.WriteLine($"Text: {text}\n");
        Console.WriteLine($"Голосних: {countVowels.Invoke(text)}");
        Console.WriteLine($"Приголосних: {countConsonants.Invoke(text)}");
        Console.WriteLine($"Довжина: {countlength.Invoke(text)}");
    }

    // Методи для обробки рядків
    // Голосні: українські та англійські (великі та малі)
    static readonly char[] Vowels = 
        { 'а', 'е', 'є', 'и', 'і', 'ї', 'о', 'у', 'ю', 'я', 
        'a', 'e', 'i', 'o', 'u' };
    // Приголосні: українські та англійські (великі та малі)
    static readonly char[] consonants =
        { 'б', 'в', 'г', 'ґ', 'д', 'ж', 'з', 'й', 'к', 'л',
        'м', 'н', 'п', 'р', 'с', 'т', 'ф', 'х', 'ц',
        'ч', 'ш', 'щ',
        'b','c','d','f','g','h','j','k','l','m','n',
        'p','q','r','s','t','v','w','x','y','z' };

    // Метод для підрахунку голосних
    public static int CountVowels(string text)
    {
        int count = 0;
        foreach (char c in text)
            if (Vowels.Contains(char.ToLower(c))) count++;
        return count;
    }
    // Метод для підрахунку приголосних
    public static int CountConsonants(string text)
    {
        int count = 0;
        foreach (char c in text)
            if (consonants.Contains(char.ToLower(c))) count++;
        return count;
    }
    // Метод для підрахунку довжини рядка
    public static int CountLength(string text) => text.Length;
}