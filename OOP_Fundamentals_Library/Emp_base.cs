using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Fundamentals_Library
{
    public abstract class Emp_base : Person
    {
        private decimal _salary;
        protected decimal Salary { get => _salary;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Зарплата не может быть отрицательной");
                _salary = value;
            }
        }

        protected Emp_base(string name, int age, decimal salary) //вызов конструктора Person
            : base(name, age)
        {
            Salary = salary;
        }

        public abstract decimal Calculat_Bonus();

        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine($"Salary: {Salary}");
        }


    }
}
