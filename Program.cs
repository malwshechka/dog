using System;

namespace DogProject
{
    class Program
    {
        class Dog
        {
            public string Name;  
            public string Breed;  
            public float Age;     

            public Dog(string name, string breed, float age)
            {
                Name = name;
                Breed = breed;
                Age = age;
            }

            public void DisplayInfo()
            {
                Console.WriteLine($"Кличка: {Name}");
                Console.WriteLine($"Порода: {Breed}");
                Console.WriteLine($"Возраст: {Age} лет");
                Console.WriteLine("---------------------------");
            }
        }

        static void Main(string[] args)
        {
            Dog dog1 = new Dog("Бим", "Овчарка", 3.5f);
            Dog dog2 = new Dog("Рекс", "Такса", 2.0f);
            Dog dog3 = new Dog("Лайка", "Хаски", 4.0f);

            dog1.DisplayInfo();
            dog2.DisplayInfo();
            dog3.DisplayInfo();

            Console.WriteLine("Программа завершена. Нажмите Enter для выхода.");
            Console.ReadLine(); 
        }
    }
}