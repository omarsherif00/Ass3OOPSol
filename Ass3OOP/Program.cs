namespace Ass3OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee[] EmpArr = new Employee[3];

            EmpArr[0] = new Employee(
                id: 1,
                name: "Omar sherif",
                gender: Gender.male,
                SecurityLevel: Security.DBA,
                salary: 80000,
                hireDate: new HireDate(25, 09, 2025)
            );

            EmpArr[1] = new Employee(
                id: 2,
                name: "mohamed",
                gender: Gender.female,
                SecurityLevel: Security.Guest,
                salary: 30000,
                hireDate: new HireDate(1, 3, 2021)
            );

            EmpArr[2] = new Employee(
                id: 3,
                name: "Ahmed",
                gender: Gender.male,
                SecurityLevel: Security.SecurityOfficer,
                salary: 100000,
                hireDate: new HireDate(20, 1, 2019)
            );

            foreach (var emp in EmpArr)
            {
                Console.WriteLine(emp);
            }
        }
    }
}
