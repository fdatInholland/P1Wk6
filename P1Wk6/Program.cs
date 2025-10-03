namespace P1Wk6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee emp = new ("Gerwin", "Van Dijken", "INF/IT", 6698.86);
            Console.WriteLine($"Employee: {emp.firstName} {emp.lastName}, Department: {emp.departement}, Salary: {emp.salary}");

            //YIKES!!
            emp.salary /= 2;

            Console.WriteLine($"Employee: {emp.firstName} {emp.lastName}, Department: {emp.departement}, Salary: {emp.salary}");


            EmployeeV2 empV2 = new("Gerwin", "Van Dijken", "INF/IT", 6698.86);
            //Console.WriteLine($"Employee: {empV2.firstName} {empV2.lastName}, Department: {empV2.departement}, Salary: {empV2.salary}");

            double sal = empV2.GetSalary();
            Console.WriteLine(sal);

            EmployeeV3 empV3 = new("Gerwin", "Van Dijken", "INF/IT", 6699.00);

            double sal3 = empV3.GetSalary();
            Console.WriteLine(sal3);
            
            //empV3.salary /= 2;



            Console.ReadLine();
        }
    }
}
