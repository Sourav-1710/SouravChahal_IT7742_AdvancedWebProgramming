using System;

namespace Lab2
{
    class Employee : Person
    {
        protected int employeeId;
        protected string department;

        public Employee(string name, int age, int empId, string dept) : base(name, age)
        {
            employeeId = empId;
            department = dept;
        }

        // Overloeded constructor
        public Employee(int empId, string dept) : base("Unknown", 18)
        {
            employeeId = empId;
            department = dept;
        }

        public int GetEmployeeId()
        {
            return employeeId;
        }

        public void SetEmployeeId(int id)
        {
            employeeId = id;
        }

        public string GetDepartment()
        {
            return department;
        }

        public void SetDepartment(string dept)
        {
            department = dept;
        }

        // override method from parent
        public override void DisplayDetails()
        {
            base.DisplayDetails();
            Console.WriteLine("Employee ID: " + employeeId + ", Department: " + department);
        }
    }
}
