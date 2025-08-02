using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Ass3OOP
{
    internal class Employee
    {

        public int ID { get; set; }
        public string? Name { get; set; }
        public Security SecurityLevel { get; set; }
        public double Salary { get; set; }

        private Gender gender;

        public HireDate? HireDate { get; set; }
        public Gender Gender
        {
            get { return gender; }
            set
            {
                if (value != Gender.male && value != Gender.female)
                    Console.WriteLine("Gender must be M or F.");
                gender = value;
            }
        }
            
        public Employee(int id, string name, Gender gender,Security SecurityLevel, double salary, HireDate hireDate)
        {
            ID = id;
            Name = name;
            Gender = gender;
           this.SecurityLevel = SecurityLevel;
            Salary = salary;
            HireDate = hireDate;
        }

        public override string ToString()
        {
            return $"ID: {ID},\nName: {Name},\nSecurity: {SecurityLevel},\nSalary:{string.Format("{0:C}", Salary)},\nGender:{Gender} ";
        }





    }
}
