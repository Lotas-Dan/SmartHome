using System;

public class Program
{
    public static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        SmartHomeFacade smartHome = new SmartHomeFacade();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("--- Система 'Розумний Дiм' ---\n" +
                "Оберiть режим (або 0 для виходу):\n" +
                "1. WakeUp (Прокинутися)\n" +
                "2. LeaveHome (Пiти з дому)\n" +
                "3. StartPartyMode (Режим вечiрки)\n" +
                "4. GoToSleep (Нiчний режим)\n" +
                "0. Вихiд");
            Console.Write("\nРежим?: ");

            string input = Console.ReadLine();
            bool errConv = int.TryParse(input, out int userInput);

            if (!errConv)
            {
                Console.WriteLine($"Помилка: '{input}' - Невiдомий ввiд. Натиснiть Enter, щоб продовжити.");
                Console.ReadLine(); 
                continue;
            }

            switch (userInput)
            {
                case 1:
                    Console.Clear(); 
                    smartHome.WakeUp(); 
                    break;
                case 2:
                    Console.Clear();
                    smartHome.LeaveHome();
                    break;
                case 3:
                    Console.Clear();
                    smartHome.StartPartyMode();
                    break;
                case 4:
                    Console.Clear();
                    smartHome.GoToSleep();
                    break;
                case 0:
                    Console.Clear();
                    Console.WriteLine("GoodBye LOX!");
                    return;
                default:
                    Console.WriteLine($"Помилка: Режиму {userInput} не iснує. Натиснiть Enter щоб продовжити.");
                    Console.ReadLine();
                    continue;
            }
            Console.WriteLine("\nНатиснiть Enter, щоб повернутися до меню...");
            Console.ReadLine();
        }
    }
}