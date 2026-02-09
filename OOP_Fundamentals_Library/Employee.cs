namespace OOP_Fundamentals_Library
{
    public class Employee : Emp_base
    {
        public string Position { get; }
        public Employee(string name, int age, decimal salary, string position) //Вызов родительского класса 
            : base(name, age, salary)
        {
            Position = position;
        }

        public override decimal Calculat_Bonus()
        {
            return Salary * 0.1m;
        }
        protected void PrintSalaryInfo()
        {
            var bonus = Calculat_Bonus();//Невозмжно вывести переменную,тк override это метод, поэтому мы её переводим в var
            Console.WriteLine($"Bonus: {bonus}");
            Console.WriteLine($"Total salary: {Salary + bonus}");
        }
        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine($"Position: {Position}");
            PrintSalaryInfo();
        }
    }
}
