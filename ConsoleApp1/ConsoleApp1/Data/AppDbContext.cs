using ConsoleApp1.Models;

namespace ConsoleApp1.Data
{
    internal class AppDbContext
    {
        public Employee[] GetAllEmployees()
        {
            Employee emp1 = new Employee
            {
                Id = 1,
                FullName = "Cefer Aliyev",
                Adress = "Baku",
                Email = "Cefer@mail.com",
                Age = 22,
                Salary = 1200
            };

            Employee emp2 = new Employee
            {
                Id = 2,
                FullName = "Ali Mammadov",
                Adress = "Ganja",
                Email = "ali@mail.com",
                Age = 30,
                Salary = 1500
            };

            Employee emp3 = new Employee
            {
                Id = 3,
                FullName = "Yusif Malikov",
                Adress = "Qabala",
                Email = "yusif@mail.com",
                Age = 25,
                Salary = 1300
            };

            Employee[] employees = new Employee[] { emp1, emp2, emp3 };

            return employees;
        }
    }
}