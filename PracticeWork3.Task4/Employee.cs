using System;

namespace PracticeWork3.Task4
{
    public class Employee
    {
        // Автоматична властивість
        public string Name { get; set; }

        // Властивість з логікою (з валідацією)
        private int age;
        public int Age
        {
            get => age;
            set
            {
                if (value < 0 || value > 120)
                {
                    throw new ArgumentException("Вік має бути від 0 до 120 років!");
                }
                age = value;
            }
        }

        // Властивість з логікою (з валідацією)
        private double salary;
        public double Salary
        {
            get => salary;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Зарплата не може бути від'ємною!");
                }
                salary = value;
            }
        }

        // Конструктор за замовчуванням
        public Employee()
        {
            Name = "Невідомо";
            Age = 0;
            Salary = 0;
        }
    }
}