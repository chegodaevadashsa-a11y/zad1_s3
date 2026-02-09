using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Fundamentals_Library
{
    public abstract class Person
    {
        private string _name;
        private int _age;

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Введите не пустое имя");
                _name = value;
            }
        }

        public int Age
        {
            get => _age;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Введите возраст больше 0");
                _age = value;
            }
        }

        protected Person(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public virtual void PrintInfo()
        {
            Console.WriteLine($"\n\n Name: {Name}\n Age: {Age}");
        }

    }
}
