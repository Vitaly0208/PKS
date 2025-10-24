using System;

namespace Program
{
    class GuessNumber
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Выберете свое число от 0 до 63");
            //int number = int.Parse(Console.ReadLine());
            if (!int.TryParse(Console.ReadLine(), out int number))
            {
                Console.WriteLine("Ошибка: неккоректный ввод");
                return;
            }
            int guess = (0 + 63) / 2;
            int max = 63;
            int min = 0;
            while (min < max)
            {
                string output = string.Format("Ваше число больше {0}", guess);
                Console.WriteLine(output);
                string answ = Console.ReadLine();
                int mmm = guess;
                if (answ == "нет" || answ == "Нет")
                {
                    max = mmm;
                    guess = (min + max) / 2;
                    Console.Write("{0}, {1}", min, max);
                }
                else if (answ == "Да" || answ == "да")
                {
                    min = mmm + 1;
                    guess = (min + max) / 2;
                    Console.Write("{0}, {1}", min, max);
                }
            }
            Console.WriteLine("Ваше число {0}", guess);
            Console.ReadLine();
        }
    }
}