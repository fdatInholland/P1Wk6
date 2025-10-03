namespace P1Wk6
{
    public class EmployeeV2
    {
        //USEFUL addition
        //public int EmployeeId;

        private string firstName, lastName;
        private string departement;
        private double salary;

        public EmployeeV2(string firstName, string lastName, string departement, double salary)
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