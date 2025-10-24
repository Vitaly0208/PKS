using System;

namespace LuckyNumbers
{
    class Digits
    {
        static void Main(string[] args)
        {
            while (true)
            {
                var number = Console.ReadLine();
                if (number.Length != 6)
                {
                    Console.WriteLine("Error, некорректный ввод");
                    return;
                }
                //while (!int.TryParse(Console.ReadLine(), out numb) || numb < 100000 || numb > 999999)
                //{
                //    Console.WriteLine("Error, некорректный ввод");
                //}
                int numb = Convert.ToInt32(number);
                int sum1 = 0;
                int sum2 = 0;
                sum1 = sum1 + numb / 100000;
                Console.WriteLine(sum1);
                sum1 = sum1 + ((numb / 10000) % 10);
                Console.WriteLine(sum1);
                sum1 = sum1 + ((numb / 1000) % 10);
                Console.WriteLine(sum1);

                sum2 = sum2 + ((numb % 1000) / 100);
                Console.WriteLine(sum2);
                sum2 = sum2 + ((numb % 100) / 10);
                Console.WriteLine(sum2);
                sum2 = sum2 + (numb % 10);
                Console.WriteLine(sum2);

                if (sum1 == sum2)
                {
                    Console.WriteLine("true");
                }
                else
                {
                    Console.WriteLine("false");
                }
            }
        }
    }
}