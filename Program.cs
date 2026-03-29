using System;
using WishGoalApp.Models;

namespace WishGoalApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== WISHGOAL - Тестування додатку ===\n");

            // 1. Створення користувача
            User user = new User("Роман Кравченко", "roman@example.com", "qwerty123");
            Console.WriteLine("Користувач створений:");
            Console.WriteLine(user);
            Console.WriteLine();

            // 2. Створення списку бажань
            WishList myWishes = new WishList("Мої цілі на 2026", user.Id);
            Console.WriteLine("Список створений:");
            Console.WriteLine(myWishes);
            Console.WriteLine();

            // 3. Додавання цілей
            Goal goal1 = new Goal("Купити ноутбук", "Lenovo Legion 5 або MacBook", new DateTime(2026, 9, 1), 1);
            Goal goal2 = new Goal("Вивчити C#", "Пройди курс та зроби проєкт", new DateTime(2026, 6, 30), 1);
            Goal goal3 = new Goal("Поїхати в Карпати", "Знайти компанію та забронювати готель", null, 3);

            myWishes.AddGoal(goal1);
            myWishes.AddGoal(goal2);
            myWishes.AddGoal(goal3);

            Console.WriteLine("Цілі додані:");
            foreach (var goal in myWishes.Goals)
            {
                Console.WriteLine($"  - {goal}");
            }
            Console.WriteLine();

            // 4. Відмітка виконання
            goal2.MarkAsCompleted();
            Console.WriteLine("Після виконання цілі 'Вивчити C#':");
            foreach (var goal in myWishes.Goals)
            {
                Console.WriteLine($"  - {goal}");
            }
            Console.WriteLine();

            // 5. Видалення цілі
            myWishes.RemoveGoal(goal3.Id);
            Console.WriteLine("Після видалення цілі 'Поїхати в Карпати':");
            Console.WriteLine(myWishes);
            Console.WriteLine();

            // 6. Статистика
            Console.WriteLine($"📊 Виконано цілей: {myWishes.GetCompletedGoalsCount()} з {myWishes.Goals.Count}");

            Console.WriteLine("\n✅ Тестування завершено!");
        }
    }
}