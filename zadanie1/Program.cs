using OOP_Fundamentals_Library;

var customer = new Customer("John", 30);

var employee = new Employee("Alice", 25, 50000, "Developer");

var manager = new Manager("Bob", 40, 80000, "IT");
manager.Team.Add(employee);

customer.PrintInfo();
employee.PrintInfo();
manager.PrintInfo();

