using System;

namespace Mars
{
    class Program
    {
        static void Main()
        {
            int n, a, b, w, h;

            Console.Write("Введите количество модулей n: ");
            while (!int.TryParse(Console.ReadLine(), out n) || n < 1 || n > 7)
            {
                Console.WriteLine("Ошибка: некорректный ввод");
            }
            Console.Write("Введите ширину модуля a: ");
            while (!int.TryParse(Console.ReadLine(), out a) && a > 0)
            {
                Console.WriteLine("Ошибка:  введите положительное целое число");
            }
            Console.Write("Введите высоту модуля b: ");
            while (!int.TryParse(Console.ReadLine(), out b) && b > 0)
            {
                Console.WriteLine("Ошибка:  введите положительное целое число");
            }
            Console.Write("Введите ширину поля w: ");
            while (!int.TryParse(Console.ReadLine(), out w) && w > 0)
            {
                Console.WriteLine("Ошибка:  введите положительное целое число");
            }
            Console.Write("Введите высоту поля h: ");
            while (!int.TryParse(Console.ReadLine(), out h) && h > 0)
            {
                Console.WriteLine("Ошибка:  введите положительное целое число");
            }

            int maxd = -1;
            for (int d = 0; ; d++)
            {
                int modWidth = a + 2 * d;
                int modHeight = b + 2 * d;

                if (modWidth > w || modHeight > h)
                    break;

                int cols = w / modWidth;
                int rows = h / modHeight;
                int res = cols * rows;

                if (res >= n)
                {
                    maxd = d;
                }
                else
                {
                    break;
                }
            }
            if (maxd == -1)
            {
                Console.WriteLine("Невозможно  разместить ни одного модуля даже без защиты.");
            }
            else
            {
                Console.WriteLine($"Максимальная толщина защиты: {maxd} метров.");
            }
        }
    }
}