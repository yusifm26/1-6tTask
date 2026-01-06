using ConsoleApp1.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Controller
{
    internal class EmployeeControler
    {
        internal class EmployeeController
        {
            private EmployeeService _employeeService;

            public EmployeeController()
            {
                _employeeService = new EmployeeService();
            }


            public void GetAll()
            {
                var employees = _employeeService.GetAll();

                foreach (var emp in employees)
                {
                    Console.WriteLine($"{emp.Id} - {emp.FullName} - {emp.Salary}");
                }
            }



            public void GetById(int id)
            {
                var emp = _employeeService.GetById(id);

                if (emp == null)
                {
                    Console.WriteLine("Employee tapılmadı");
                    return;
                }

                Console.WriteLine($"{emp.Id} | {emp.FullName} | {emp.Email} | {emp.Salary}");
            }



            public void SearchByFullName(string fullname)
            {
                var result = _employeeService.SearchByFullName(fullname);

                if (result.Count == 0)
                {
                    Console.WriteLine("Uyğun employee tapılmadı");
                    return;
                }

                foreach (var emp in result)
                {
                    Console.WriteLine($"{emp.Id} - {emp.FullName}");
                }
            }



            public void FilterByAddress(string address)
            {
                var result = _employeeService.FilterByAddress(address);

                if (result.Length == 0)
                {
                    Console.WriteLine("Bu ünvana uyğun employee tapılmadı");
                    return;
                }

                foreach (var emp in result)
                {
                    Console.WriteLine($"{emp.Id} - {emp.FullName} - {emp.Adress} - {emp.Salary}");
                }
            }
        }
    }
    
