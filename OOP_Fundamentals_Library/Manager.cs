using System.Threading.Tasks;

namespace OOP_Fundamentals_Library
{
    public class Manager : Emp_base
    {
        public string Department { get; }
        public List<Employee> Team {  get; }


        public Manager(string name, int age, decimal salary, string department)//Вызов родительского класса
            : base(name, age, salary)
        {
            Department = department;
            Team = new List<Employee>();
        }
        public override decimal Calculat_Bonus()
        {
            return Salary * 0.2m + (Team.Count * 100);
        }
        protected void PrintSalaryInfo()
        {
            var bonus = Calculat_Bonus(); //Невозмжно вывести переменную,тк override это метод, поэтому мы её переводим в var
            Console.WriteLine($"Bonus: {bonus}");
            Console.WriteLine($"Total salary: {Salary + bonus}");
        }
        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine($"Department: {Department}, Team size: {Team.Count}");
            PrintSalaryInfo();
        }

    }
}
