using System;

namespace CoffeeMachine
{
    class Program
    {
        static void Main()
        {
            int water;
            while (true)
            {
                Console.Write("Введите количество вод: ");
                string inputWater = Console.ReadLine();
                if (int.TryParse(inputWater, out water) && water >= 0)
                {
                    break;
                }
                Console.WriteLine("Ошибка: неккоректный ввод");
            }
            int milk;
            while (true)
            {
                Console.Write("Введите количество молока : ");
                string inputMilk = Console.ReadLine();
                if (int.TryParse(inputMilk, out milk) && milk >= 0)
                {
                    break;
                }
                Console.WriteLine("Ошибка: некоректный ввод");
            }


            int americanos = 0;
                int lattes = 0;
                const int wAmerica = 300;
                const int wLatte = 30;
                const int lLatte = 270;
                const int pAmerica = 150;
                const int pLatte = 170;

                while (true)
                {
                    bool isAmerica = water >= wAmerica;
                    bool isLatte = (water >= wLatte) && (milk >= lLatte);

                    if (!isAmerica && !isLatte)
                    {
                        Console.WriteLine("ОТЧЁТ:");
                        Console.WriteLine("Ингредиентов осталось:");
                        Console.WriteLine($"Вода: {water} мл");
                        Console.WriteLine($"Молоко: {milk} мл");
                        Console.WriteLine($"Кружек американо приготовлено: {americanos}");
                        Console.WriteLine($"Кружек латте приготовлено: {lattes}");
                        int total = americanos * pAmerica + lattes * pLatte;
                        Console.WriteLine($"Итого: {total} рублей.");
                        break;
                    }

                    Console.Write("Выберите напиток американо/латте: ");

                    string input = Console.ReadLine();
                    if (input == "американо")
                    {
                        if (water < wAmerica)
                        {
                            Console.WriteLine("Не хватает воды");
                        }
                        else
                        {
                            water -= wAmerica;
                            americanos++;
                            Console.WriteLine("Ваш напиток готов.");
                        }
                    }
                    else if (input == "латте")
                    {
                        if (water < wLatte)
                        {
                            Console.WriteLine("Не хватает воды");
                        }
                        else if (milk < lLatte)
                        {
                            Console.WriteLine("Не хватает молока");
                        }
                        else
                        {
                            water -= wLatte;
                            milk -= lLatte;
                            lattes++;
                            Console.WriteLine("Ваш напиток готов.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Некорректный выбор");
                    }
                }
            }
        }

    
}