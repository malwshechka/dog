using System;

namespace DogProject
{
    class Program
    {
        // Класс Собака внутри одного файла
        class Dog
        {
            public string Name;   // кличка собаки
            public string Breed;  // порода
            public float Age;     // возраст в годах

            // Конструктор с параметрами
            public Dog(string name, string breed, float age)
            {
                Name = name;
                Breed = breed;
                Age = age;
            }

            // Метод для вывода информации о собаке
            public void DisplayInfo()
            {
                Console.WriteLine($"Кличка: {Name}");
                Console.WriteLine($"Порода: {Breed}");
                Console.WriteLine($"Возраст: {Age} лет");
                Console.WriteLine("---------------------------");
                Console.WriteLine("--------********---------");
            }
        }

        static void Main(string[] args)
        {
            // Создаем несколько объектов класса Dog
            Dog dog1 = new Dog("Бим", "Овчарка", 3.5f);
            Dog dog2 = new Dog("Рекс", "Такса", 2.0f);
            Dog dog3 = new Dog("Лайка", "Хаски", 4.0f);

            // Вывод информации о каждой собаке
            dog1.DisplayInfo();
            dog2.DisplayInfo();
            dog3.DisplayInfo();

            Console.WriteLine("Программа завершена. Нажмите Enter для выхода.");
            Console.ReadLine(); // чтобы окно консоли не закрылось сразу
        }
    }
}