using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace P1Wk6
{
    internal class EmployeeV3
    {
        //USEFUL addition
        //private readonly int _employeeId; 

        //public int EmployeeId
        //{
        //    get { return _employeeId; }
        //}

        private string firstName { get; set; } //read write only property
        private string lastName { get; set; } //read write only property
        private string departement { get; set; } //read write only property
        public double salary { get; private set; } //read only property

        public EmployeeV3(string firstName, string lastName, string departement, double salary)
        {
            this.firstName = firstName;
            this.lastName = lastName;
            this.departement = departement;
            this.salary = salary;
        }

        public double GetSalary()
        {
            return salary;
        }
    }
}
