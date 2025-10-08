using System;

namespace PracticeWork3.Task4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Employee emp = new Employee();

            // Встановлення значень
            emp.Name = "Іван";
            emp.Age = 25; // З валідацією
            emp.Salary = 5000; // З валідацією

            // Вивід значень
            Console.WriteLine($"Ім'я: {emp.Name}");
            Console.WriteLine($"Вік: {emp.Age}");
            Console.WriteLine($"Зарплата: {emp.Salary:F2}");

            // Тестування зміни значень
            try
            {
                emp.Age = -5; // Має викинути виняток
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            try
            {
                emp.Salary = -1000; // Має викинути виняток
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            Console.ReadLine(); // Затримка консолі
        }
    }
}