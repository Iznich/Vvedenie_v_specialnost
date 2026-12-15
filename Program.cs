// namespace Lab3;
using System;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        bool always = true;
        while (always)
        {
            Console.WriteLine("\nМеню выбора действий.");
            Console.WriteLine("выберите действие от 1 до 4, где:\n 1 - игра: Отгадай ответ\n 2 - Об авторе\n 3 - сортирвка массива\n 4 - Выход");

            int Choice = ReadIntConsole();
            switch (Choice)
                {
                    case 1:
                        {
                            Game();
                            break;
                        }

                    case 2:
                        Author();
                        break;
                    
                    case 3:
                        ArraySorting();
                        break;

                    case 4:
                        always = !Exit();
                        break;

                    default:
                        Console.WriteLine("Ошибка");
                        break;           
                }
        }

    }
    static int ReadIntConsole()
    {
        int Result;
        while (!int.TryParse(Console.ReadLine(), out Result))
        {
            Console.WriteLine("Ошибка! Введите цифру от 1 до 4");
        }
        return Result;
    }
    static double ReadDoubleConsole()
    {
        double Result;
        while (!double.TryParse(Console.ReadLine(), out Result))
        {
            Console.WriteLine("Ошибка! Введите число");
        }
        return Result;
    }
    static void Game()
    {
        const double PI = Math.PI;
        double a, b, result;
        b = 0;

        Console.WriteLine("Введите число a:");
        a = ReadDoubleConsole();
        a = a * PI / 180;
        bool isBcorrect = false;
        while (!isBcorrect)
        {
        Console.Write("Введите число b для которого cos(b) не отрицателен: ");
        b = ReadDoubleConsole();
        if (Math.Cos(b*PI/180) < 0)
            {
            Console.WriteLine("cos(b) отрицателен");
            }
        else
            {
                isBcorrect = true;
            }
        }

        b = b * PI / 180;

        Console.WriteLine("Формула:\nf = sin^2((3pi/4)+a/3) + корень из (cos b)");
        result = calc(a,b);
        Play(result);
    }
    static double calc(double a, double b)
    {
        const double PI = Math.PI;
        return Math.Round(Math.Pow(Math.Sin(3 * PI / 4 + a / 3), 2) + Math.Sqrt(Math.Cos(b)), 2);
    }
    static void Play(double result)
    {
        int attempt = 0;
        double answer = double.MaxValue;
        while (attempt < 3 && answer != result)
        {
            Console.WriteLine($"Попытка {attempt + 1} из 3. Введите ваш ответ");
            if (double.TryParse(Console.ReadLine(), out answer))
            {
                if (answer != result)
                    {
                        Console.WriteLine("Ответ неверный");
                        attempt += 1;
                    }
                else
                    Console.WriteLine("Ответ верный");
            }
            else
                Console.WriteLine("Вводите только числа");

            if (attempt == 3 && answer != result)
            {
                Console.WriteLine($"Правильный ответ был: {result}");
            }
        }        
    }
    static void Author()
    {
        Console.WriteLine("ФИО студента:\nКапитонов Николай Сергеевич\nгруппа: 6106-090301D\n");
    }
    static bool Exit()
    {
        Console.WriteLine("Вы точно хотите выйти? д - да, н - нет");
        string s = Console.ReadLine();
        while (s != "д" && s != "н")
        {
            Console.WriteLine("Ошибка! Введите д или н");
            Console.WriteLine("Вы точно хотите выйти? д - да, н - нет");
            s = Console.ReadLine();
        }
        if (s == "д")
        {
            return true;
        }
        else
            Console.WriteLine("Отмена");
            return false;
    }
    static int ArrayLength()
    {
        int Length;
        while (true)
        {
            Console.WriteLine("Введите размер массива n больше 0");
            Length = ReadIntConsole();
            if (Length > 0)
            {
                break;
            }
            Console.WriteLine("Размер массива должен быть больше 0");
        }
        return Length;
    }
    static int[] CreateArray(int Length)
    {
        int[] array = new int[Length];
        Random rand = new Random();
        for (int i = 0; i < Length; i++)
        {
            array[i] = rand.Next();
        }
        return array;
    }
    static int[] CloneArray(int[] OriginalArray)
    {
        return (int[])OriginalArray.Clone();
    }
    static void PrintArray(int[] Originalarray)
    {
        if (Originalarray.Length > 10)
        {
            Console.WriteLine("Массивы не могут быть выведены т.к. их длина больше 10");
        }
        else
        {
            Console.WriteLine(string.Join(", ", Originalarray));
        }
    }
    static int[] GnomeSort(int[] array)
    {
        int index = 0;
        while (index < array.Length)
        {
            if (index == 0)
            {
                index++;
                continue;
            }
            if (array[index] >= array[index-1])
            {
                index++;
            }
            else
            {
                int temp = array[index];
                array[index] = array[index-1];
                array[index-1] = temp;
                index--;
            }
        }
        return array;
    }
    static int[] CocktailSort (int[] array)
    {
        bool swaped = true;
        int start = 0;
        int end = array.Length - 1;

        while(swaped)
        {
            swaped = false;

            for (int i = start; i < end; ++i)
            {
                if (array[i] > array[i + 1])
                {
                    int temp = array[i];
                    array[i] = array[i+1];
                    array[i+1] = temp;
                    swaped = true;
                }
            }

            if (!swaped)
            {
                break;
            }

            end--;
            swaped = false;

            for (int i = end - 1; i >= start; i--)
            {
                if (array[i] > array[i+1])
                {
                    int temp = array[i];
                    array[i] = array[i+1];
                    array[i+1] = temp;
                    swaped = true;
                }
            }
            start++;
        }
        return array;
    }
    static void ArraySorting()
    {
        int size = ArrayLength();
        int[] originalArray = CreateArray(size);
        int[] Gnome = CloneArray(originalArray);
        int[] Coctail = CloneArray(originalArray);

        Console.WriteLine("Исходный массив:");
        PrintArray(originalArray);

        Stopwatch swGnome = new Stopwatch();
        swGnome.Start();
        Gnome = GnomeSort(Gnome);
        swGnome.Stop();

        Stopwatch swCoctail = new Stopwatch();
        swCoctail.Start();
        Coctail = CocktailSort(Coctail);
        swCoctail.Stop();

        Console.WriteLine("\nМассив после сортировки:");
        PrintArray(Gnome);

        Console.WriteLine($"\nВремя выполнения гномьей сортировки:\n {swGnome.Elapsed.TotalMilliseconds} мс");
        Console.WriteLine($"\nВремя выполнения сортировки перемешевания:\n {swCoctail.Elapsed.TotalMilliseconds} мс");
    }
}
