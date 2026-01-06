using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Models
{
    internal class Employee : BaseEntity
    {        
        public int Age { get; set; }
        public int Salary { get; set; }
        public string FullName { get; set; }
        public string Adress { get; set; }
        public string Email { get; set; }
    }
}
