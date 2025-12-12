using System;
using System.Linq;

namespace OOP_Lab2
{
    public enum AnimalType { Ссавець, Птах, Рептилія, Амфібія, Риба, Комаха }
    public enum Diet { Рослиноїдна, Мясоїдна, Всеїдна }
    public enum Habitat { Ліс, Пустеля, Океан, Прісноводні, Степ, Гори }

    public class Animal
    {
        private string _name;
        private AnimalType _type;
        private int _age;
        private double _weight;
        private DateTime _birthDate;
        private Diet _diet;
        private Habitat _habitat;

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Назва не може бути порожньою.");
                if (value.Length < 2 || value.Length > 50)
                    throw new ArgumentException("Назва повинна містити від 2 до 50 символів.");
                if (!value.All(c => char.IsLetter(c) || c == ' '))
                    throw new ArgumentException("Назва може містити лише літери та пробіли.");
                _name = value;
            }
        }

        public AnimalType Type { get => _type; set => _type = value; }
        public int Age
        {
            get => _age;
            set
            {
                if (value < 0 || value > 200)
                    throw new ArgumentException("Вік повинен бути в діапазоні від 0 до 200 років.");
                _age = value;
            }
        }
        public double Weight
        {
            get => _weight;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Вага не може бути від’ємною.");
                _weight = value;
            }
        }
        public DateTime BirthDate { get => _birthDate; set => _birthDate = value; }
        public Diet AnimalDiet { get => _diet; set => _diet = value; }
        public Habitat AnimalHabitat { get => _habitat; set => _habitat = value; }

        // Автовластивість з значенням за замовчуванням
        public string LastFed { get; private set; } = "Ніколи";

        // Обчислювальна властивість
        public string AgeCategory
        {
            get
            {
                if (Age < 2) return "Молода";
                if (Age < 10) return "Доросла";
                return "Стара";
            }
        }

        public Animal(string name, AnimalType type, int age, double weight, DateTime birthDate, Diet diet, Habitat habitat)
        {
            Name = name;
            Type = type;
            Age = age;
            Weight = weight;
            BirthDate = birthDate;
            AnimalDiet = diet;
            AnimalHabitat = habitat;
        }

        // Демонстрація поведінки
        public void Feed()
        {
            LastFed = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            Console.WriteLine($"{Name} був нагодований. Час останнього годування: {LastFed}");
        }

        public void Grow(double kg)
        {
            if (kg <= 0)
                throw new ArgumentException("Збільшення ваги повинно бути більше 0.");
            Weight += kg;
            Console.WriteLine($"{Name} додав {kg} кг. Нова вага: {Weight} кг");
        }

        public string GetDescription()
        {
            return $"{Name} ({Type}) - Вік: {Age} років, Вага: {Weight} кг, Раціон: {AnimalDiet}, Середовище: {AnimalHabitat}, Дата народження: {BirthDate:dd.MM.yyyy}, Категорія віку: {AgeCategory}, Останнє годування: {LastFed}";
        }
    }
}
