using System;

namespace BacteriaSimulation
{
    class Program
    {
        static void Main()
        {
            int bacteria;
            while (true)
            {
                Console.Write("Введите количество бактерий: ");
                if (int.TryParse(Console.ReadLine(), out bacteria) && bacteria >= 0)
                    break;
                Console.WriteLine("Ошибка неккоректный ввод");
            }
            int antibioticDrops;
            while (true)
            {
                Console.Write("Введите количество антибиотика: ");
                if (int.TryParse(Console.ReadLine(), out antibioticDrops) && antibioticDrops >= 0)
                    break;
                Console.WriteLine("Ошибка: неккоректный ввод");
            }

            if (bacteria == 0)
            {
                Console.WriteLine("Бактерий нет. Симуляция завершена.");
                return;
            }
            if (antibioticDrops == 0)
            {
                Console.WriteLine("Антибиотик не добавлен. Бактерии не уничтожаются.");
                return;
            }

            int hour = 0;
            int maxEffectiveHours = Math.Min(antibioticDrops, 10);

            while (bacteria > 0 && hour < maxEffectiveHours)
            {
                hour++;
                bacteria *= 2;
                int kill = 11 - hour;
                if (kill < 0) 
                    kill = 0;
                if (bacteria < kill)
                    bacteria = 0;
                else
                    bacteria -= kill;

                Console.WriteLine($"После {hour} часа осталось {bacteria} бактерий");

                if (bacteria == 0)
                    break;
            }
        }
    }
}