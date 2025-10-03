namespace P1Wk6
{
    public class Employee
    {
        //USEFUL addition
        //public int EmployeeId;
        
        public string firstName, lastName;
        public string departement;
        public double salary;

        public Employee(string firstName, string lastName, string departement, double salary)
        {
            this.firstName = firstName;
            this.lastName = lastName;
            this.departement = departement;
            this.salary = salary;
        }
    }
}
