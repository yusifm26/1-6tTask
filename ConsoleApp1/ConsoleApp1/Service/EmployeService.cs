using ConsoleApp1.Data;
using ConsoleApp1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Services
{
    internal class EmployeeService
    {
        private readonly AppDbContext _context;

        public EmployeeService()
        {
            _context = new AppDbContext();
        }

        public Employee[] GetAll()
        {
            return _context.GetAllEmployees();
        }

        public Employee GetById(int id)
        {
            foreach (var emp in _context.GetAllEmployees())
            {
                if (emp.Id == id)
                    return emp;
            }
            return null;
        }

        public Employee[] SearchByFullName(string fullname)
        {
            return _context.GetAllEmployees()
                           .Where(e => e.FullName.ToLower().Contains(fullname.ToLower()))
                           .ToArray();
        }

        public Employee[] FilterByAddress(string address)
        {
            return _context.GetAllEmployees()
                           .Where(e => e.Adress.ToLower() == address.ToLower())
                           .ToArray();
        }
    }
}