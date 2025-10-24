using System;

namespace ArcthSeriesCalculator
{
    class Program
    {
        static void Main()
        {
            while (true)
            {
                Console.WriteLine("Введите х");
                if (!double.TryParse(Console.ReadLine(), out double x1))
                {
                    Console.WriteLine("Ошибка: неккоректный ввод");
                    return;
                }
                //double x1 = Convert.ToDouble(Console.ReadLine());
                if (Math.Abs(x1) >= 1)
                {
                    Console.WriteLine("Ошибка: |x| должно быть строго меньше 1.");
                    return;
                }

                Console.WriteLine("Введите E");
                if (!double.TryParse(Console.ReadLine(), out double eps))
                {
                    Console.WriteLine("Ошибка: неккоректный ввод");
                    return;
                }
                if (eps <= 0 || eps >= 0.01)
                {
                    Console.WriteLine("Ошибка: ε должно быть положительным и меньше 0.01.");
                    return;
                }

                double res = 0.0;
                int n = 0;
                double term;
                do
                {
                    term = Math.Pow(x1, 2 * n + 1) / (2 * n + 1);
                    res += term;
                    n++;
                } while (Math.Abs(term) > eps);

                Console.WriteLine($"\nРезультат вычисления arcth({x1}): {res:F8}");

                Console.WriteLine("Введите х");
                if (!double.TryParse(Console.ReadLine(), out double x2))
                {
                    Console.WriteLine("Ошибка: неккоректный ввод");
                    return;
                }
                if (Math.Abs(x2) >= 1)
                {
                    Console.WriteLine("Ошибка: |x| должно быть строго меньше 1.");
                    return;
                }
                Console.WriteLine("Введите номер ряда");
                Console.WriteLine("Введите х");
                if (!int.TryParse(Console.ReadLine(), out int nTerm))
                {
                    Console.WriteLine("Ошибка: неккоректный ввод");
                    return;
                }
                if (nTerm < 0)
                {
                    Console.WriteLine("Ошибка: n должно быть неотрицательным целым числом.");
                    return;
                }

                double nthTerm = Math.Pow(x2, 2 * nTerm + 1) / (2 * nTerm + 1);
                Console.WriteLine($"\n{nTerm}-й член ряда при x = {x2}: {nthTerm:F8}");
                Console.ReadLine();

            }
        }
    }
}