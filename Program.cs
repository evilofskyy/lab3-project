﻿using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

class Program
{
    static void Main()//меню
    {
        bool isRunning = true;

        while (isRunning)
        {
            string[] menu = { "1.Отгадай ответ", "2.Об авторе", "3.Сортировка массива", "4.Выход" };
            int index = 0;

            while (true)
            {
                Console.Clear();
                for (int i = 0; i < menu.Length; i++)
                {
                    if (i == index)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine($"{menu[i]}");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($" {menu[i]}");
                    }
                }

                ConsoleKey key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.UpArrow && index > 0) index--;
                if (key == ConsoleKey.DownArrow && index < menu.Length - 1) index++;
                if (key == ConsoleKey.Enter) break;
            }

            switch (index)
            {
                case 0:
                    PlayGuessGame();
                    break;

                case 1:
                    AuthorInfo();
                    Console.ReadKey();
                    break;

                case 2:
                    SortMenuAction();
                    Console.ReadKey();
                    break;
                case 3:
                    isRunning = Exit();
                    break;

            }
        }
    }

    //БЛОК МЕТОДОВ ДЛЯ МЕНЮ

    static void AuthorInfo()
    {
        Console.WriteLine("\n>o)\n(_>\n");
        Console.WriteLine("Бородин Матвей Александрович 6101-090301D");
    }

    static bool Exit()
    {
        Console.WriteLine("Вы уверены что хотите выйти?(д/н)\n Нажмите на нужную клавишу");
        while (true)
        {
            ConsoleKeyInfo choice = Console.ReadKey(true);
            if (choice.KeyChar == 'д') return false;
            else if (choice.KeyChar == 'н') return true;
            Console.WriteLine("Ошибка! Введите заново");
        }
    }


    static void SortMenuAction() //Логика пункта сортировка массивов из меню
    {
        int length = ArrLength();
        int[] sortedGnome;
        int[] sortedShell;
        double[] timesShell = new double[10];
        double[] timesGnome = new double[10];
        double avgTimerSortGnome = 1;
        double avgTimerSortShell = 1;

        for (int i = 0; i < 10; i++)//прогреваем массив
        {
            GnomeSort(ArrCreate(length));
        }
        for (int i = 0; i < 10; i++)//прогреваем массив
        {
            ShellSort(ArrCreate(length));

        }

        for (int i = 0; i < 10; i++)//среднее время за 10 массивов
        {
            Console.WriteLine($"\nМассив № {i+1}");
            int[] originalArray = ArrCreate(length);
            int[] arrayForGnome = ArrCopy(originalArray);
            int[] arrayForShell = ArrCopy(originalArray);

            Console.WriteLine("\nМассив до сортировки:");
            ArrOutput(originalArray);


            Stopwatch timerGnome = Stopwatch.StartNew();
            sortedGnome = GnomeSort(arrayForGnome);
            timerGnome.Stop();
            Console.WriteLine("\nМассив после гномьей сортировки:");
            ArrOutput(sortedGnome);
            timesGnome[i] = timerGnome.Elapsed.TotalMilliseconds;

            Stopwatch timerShell = Stopwatch.StartNew();
            sortedShell = ShellSort(arrayForShell);
            timerShell.Stop();
            Console.WriteLine("\nМассив после сортировки Шелла:");
            ArrOutput(sortedShell);
            timesShell[i] = timerShell.Elapsed.TotalMilliseconds;

        }
        avgTimerSortGnome = timesGnome.Average();
        avgTimerSortShell = timesShell.Average();

        Console.WriteLine($"\nВремя гномьей сортировки: {avgTimerSortGnome} мс");
        Console.WriteLine($"Время сортировки Шелла: {avgTimerSortShell} мс");

        if (avgTimerSortGnome < avgTimerSortShell)
            Console.WriteLine("\nГномья сортировка оказалась быстрее!");
        else if (avgTimerSortShell < avgTimerSortGnome)
            Console.WriteLine("\nСортировка Шелла оказалась быстрее!");
        else
            Console.WriteLine("\nОбе сортировки выполнились за одинаковое время.");
    }

    static void PlayGuessGame() //Пункт 1 из меню
    {
        Console.Write("Введите число a: ");
        double a = InputNumberDouble();

        Console.Write("Введите число b: ");
        double b = InputNumberDouble();

        double f = FuncCount(a, b);
        Console.WriteLine($"\nОтвет игры: {GuessGame(f, a, b)}");
        Console.ReadKey();
    }


    //БЛОК ВСПОМОГАТЕЛЬНЫХ МЕТОДОВ

    static double InputNumberDouble()//ввод double
    {
        double number;
        while (!double.TryParse(Console.ReadLine(), out number))
        {
            Console.Write("Ошибка! Введите число заново: ");
        }
        return number;
    }

    static int InputNumberInt()//ввод int
    {
        int number;
        while (!int.TryParse(Console.ReadLine(), out number))
        {
            Console.Write("Ошибка! Введите число заново: ");
        }
        return number;
    }

    static double FuncCount(double a, double b)//подсчёт функции
    {
        const double pi = Math.PI;
        return Math.Pow(Math.Sin(3 * pi / 4 + a * pi / 180 / 3), 2) + Math.Sqrt(Math.Cos(b * pi / 180));
    }

    static double GuessGame(double f, double a, double b)//логика игры
    {
        double answer;
        Console.WriteLine("sin²((3 *  π) / 4 + a / 3) + √(cos b)");
        Console.WriteLine($"\nЗначение а= {a}, Значение b= {b}");

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine("\nВведите предполагаемый ответ: ");
            answer = InputNumberDouble();

            if (answer == Math.Round(f, 2))
            {
                Console.WriteLine("Ваш ответ верный!");
                break;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ваш ответ неверный. Попробуйте заново");
                Console.ResetColor();
            }
        }
        return Math.Round(f, 2);
    }

    static int ArrLength()// длинна массива
    {
        Console.WriteLine("Введите длину массива: ");
        int length = InputNumberInt();
        while (length <= 0)
        {
            Console.WriteLine("Ошибка! Длина массива не может быть меньше или равна нулю, введите заново: ");
            length = InputNumberInt();
        }
        return length;
    }

    static int[] ArrCreate(int length)//создание+заполнение массива
    {
        int[] arr = new int[length];
        Random random = new Random();
        for (int i = 0; i < length; i++)
        {
            arr[i] = random.Next(-1000, 1000);
        }
        return arr;
    }

    static int[] ArrCopy(int[] arr)//копирование массива
    {
        int[] arrCopy = new int[arr.Length];

        for (int i = 0; i < arr.Length; i++)
        {
            arrCopy[i] = arr[i];
        }
        return arrCopy;
    }

    static void ArrOutput(int[] arr)//выведение массива
    {
        const int MaxLength = 10;
        if (arr.Length > MaxLength)
        {
            Console.WriteLine($"Массивы не могут быть выведены на экран, так как длина массива больше {MaxLength}.");
        }
        else
        {
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write($"{arr[i]} ");
            }
            Console.WriteLine();
        }
    }

    static int[] GnomeSort(int[] arr)//гномья сортировка
    {
        int index = 0;
        while (index < arr.Length)
        {
            if (index == 0)
            {
                index++;
            }
            else if (arr[index] >= arr[index - 1])
            {
                index++;
            }
            else
            {
                int temp = arr[index];
                arr[index] = arr[index - 1];
                arr[index - 1] = temp;
                index--;
            }
        }
        return arr;
    }

    static int[] ShellSort(int[] arr)//сортировка Шелла
    {
        for (int gap = arr.Length / 2; gap > 0; gap /= 2)
        {
            for (int i = gap; i < arr.Length; i++)
            {
                int temp = arr[i];
                int j;
                for (j = i; j >= gap && arr[j - gap] > temp; j -= gap)
                {
                    arr[j] = arr[j - gap];
                }
                arr[j] = temp;
            }
        }
        return arr;
    }
}