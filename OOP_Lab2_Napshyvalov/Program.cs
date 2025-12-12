using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace OOP_Lab2
{
    class Program
    {
        static List<Animal> animals = new List<Animal>();

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\n=== Меню ===");
                Console.WriteLine("1) Додати тварину");
                Console.WriteLine("2) Переглянути всі тварини");
                Console.WriteLine("3) Знайти тварину");
                Console.WriteLine("4) Продемонструвати поведінку");
                Console.WriteLine("5) Видалити тварину");
                Console.WriteLine("6) Вийти з програми");
                Console.Write("Оберіть пункт: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": AddAnimal(); break;
                    case "2": ShowAllAnimals(); break;
                    case "3": FindAnimal(); break;
                    case "4": DemonstrateBehavior(); break;
                    case "5": RemoveAnimal(); break;
                    case "6": return;
                    default: Console.WriteLine("Некоректний пункт. Спробуйте ще раз."); break;
                }
            }
        }

        static void AddAnimal()
        {
            string name;
            while (true)
            {
                Console.Write("Введіть назву: ");
                name = Console.ReadLine();
                try
                {
                    if (string.IsNullOrWhiteSpace(name))
                        throw new ArgumentException();
                    if (!name.All(c => char.IsLetter(c) || c == ' '))
                        throw new ArgumentException();
                    break;
                }
                catch
                {
                    Console.WriteLine("Помилка: Назва може містити лише літери та пробіли.");
                }
            }

            Console.WriteLine("Оберіть тип:");
            foreach (var t in Enum.GetValues(typeof(AnimalType)))
                Console.WriteLine($"{(int)t}-{t}");
            AnimalType type;
            while (!Enum.TryParse<AnimalType>(Console.ReadLine(), out type) || !Enum.IsDefined(typeof(AnimalType), type))
                Console.WriteLine("Некоректний вибір. Спробуйте ще раз.");

            int age;
            while (true)
            {
                Console.Write("Введіть вік (0-200): ");
                if (int.TryParse(Console.ReadLine(), out age) && age >= 0 && age <= 200) break;
                Console.WriteLine("Некоректне значення віку.");
            }

            double weight;
            while (true)
            {
                Console.Write("Введіть вагу (кг): ");
                if (double.TryParse(Console.ReadLine(), out weight) && weight >= 0) break;
                Console.WriteLine("Некоректне значення ваги.");
            }

            DateTime birthDate;
            while (true)
            {
                Console.Write("Введіть дату народження (дд.мм.рррр): ");
                string input = Console.ReadLine();
                if (DateTime.TryParseExact(input, "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out birthDate))
                    break;
                Console.WriteLine("Некоректна дата. Спробуйте ще раз у форматі дд.мм.рррр.");
            }

            Console.WriteLine("Оберіть раціон:");
            foreach (var d in Enum.GetValues(typeof(Diet)))
                Console.WriteLine($"{(int)d}-{d}");
            Diet diet;
            while (!Enum.TryParse<Diet>(Console.ReadLine(), out diet) || !Enum.IsDefined(typeof(Diet), diet))
                Console.WriteLine("Некоректний вибір. Спробуйте ще раз.");

            Console.WriteLine("Оберіть середовище:");
            foreach (var h in Enum.GetValues(typeof(Habitat)))
                Console.WriteLine($"{(int)h}-{h}");
            Habitat habitat;
            while (!Enum.TryParse<Habitat>(Console.ReadLine(), out habitat) || !Enum.IsDefined(typeof(Habitat), habitat))
                Console.WriteLine("Некоректний вибір. Спробуйте ще раз.");

            Animal newAnimal = new Animal(name, type, age, weight, birthDate, diet, habitat);
            animals.Add(newAnimal);
            Console.WriteLine("Тварину успішно додано!");
            Console.WriteLine(newAnimal.GetDescription());
        }

        static void ShowAllAnimals()
        {
            if (!animals.Any())
            {
                Console.WriteLine("Список тварин порожній.");
                return;
            }
            Console.WriteLine("\n=== Всі тварини ===");
            foreach (var a in animals)
                Console.WriteLine(a.GetDescription());
        }

        static void FindAnimal()
        {
            Console.Write("Введіть назву тварини для пошуку: ");
            string searchName = Console.ReadLine();
            var found = animals.Where(a => a.Name.ToLower().Contains(searchName.ToLower())).ToList();
            if (!found.Any())
            {
                Console.WriteLine("Тварину не знайдено.");
                return;
            }
            Console.WriteLine("Знайдені тварини:");
            foreach (var a in found)
                Console.WriteLine(a.GetDescription());
        }

        static void DemonstrateBehavior()
        {
            Console.Write("Введіть назву тварини для демонстрації поведінки: ");
            string name = Console.ReadLine();
            var animal = animals.FirstOrDefault(a => a.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (animal == null)
            {
                Console.WriteLine("Тварину не знайдено.");
                return;
            }

            Console.WriteLine("Оберіть дію: 1-Нагодувати, 2-Додати вагу");
            string action = Console.ReadLine();
            switch (action)
            {
                case "1": animal.Feed(); break;
                case "2":
                    Console.Write("Введіть додаткову вагу (кг): ");
                    if (double.TryParse(Console.ReadLine(), out double kg)) animal.Grow(kg);
                    else Console.WriteLine("Некоректне значення.");
                    break;
                default: Console.WriteLine("Некоректна дія."); break;
            }
        }

        static void RemoveAnimal()
        {
            Console.Write("Введіть назву тварини для видалення: ");
            string name = Console.ReadLine();
            var animal = animals.FirstOrDefault(a => a.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (animal == null)
            {
                Console.WriteLine("Тварину не знайдено.");
                return;
            }
            animals.Remove(animal);
            Console.WriteLine($"{name} успішно видалено.");
        }
    }
}
