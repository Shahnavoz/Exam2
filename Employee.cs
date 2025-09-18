using System;
namespace ExamTasks
{
    public class Employee
    {
        string Name;
        double Salary;

        public Employee(string name, double salary)
        {
            Name = name;
            Salary = salary;
        }

        public void IncreaseSalary(double percent)
        {
            Salary+=(Salary * percent) / 100;
        }

        public void ShowInfo()
        {
            System.Console.WriteLine($"Name: {Name}, Salary: {Salary}");
        }
    }
}