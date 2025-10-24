using System;
using System.Numerics;

namespace Fraction
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Введите первое число");
                int M;

                int N;

                static int NOD(int a, int b)
                {
                    a = Math.Abs(a);
                    b = Math.Abs(b);

                    if (b == 0)
                        return a;
                    return NOD(b, a % b);
                }

                while (!int.TryParse(Console.ReadLine(), out M) || !int.TryParse(Console.ReadLine(), out N) || N == 0)
                {
                    Console.WriteLine("Error, некорректный ввод");
                }
                int nod = NOD(M, N);
                while (nod != 1)
                {
                    M = (M / nod);
                    N = (N / nod);
                    nod = NOD(M, N);
                }
                if (M % N == 0)
                {
                    int res = M / N;
                    if (M < 0 && N > 0)
                    {
                        Console.WriteLine(-res);
                    }
                    if (N < 0 && M > 0)
                    {
                        Console.WriteLine(-res);
                    }
                    if (M < 0 && N < 0)
                    {
                        Console.WriteLine(res);
                    }
                    if (M > 0 && N > 0)
                    {
                        Console.WriteLine(res);
                    }
                }
                else
                {
                    if (M < 0 && N > 0)
                    {
                        Console.WriteLine("- " + -M + "/" + N);
                    }
                    if (N < 0 && M > 0)
                    {
                        Console.WriteLine("-" + M + "/" + -N);
                    }
                    if (M < 0 && N < 0)
                    {
                        Console.WriteLine(-M + "/" + -N);
                    }
                    if (M > 0 && N > 0)
                    {
                        Console.WriteLine(M + "/" + N);
                    }

                }

            }
        }
    }
}