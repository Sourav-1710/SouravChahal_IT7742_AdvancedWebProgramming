using System;

namespace Lab2
{
    class Manager : Employee
    {
        private int teamSize;

        public Manager(string name, int age, int empId, string dept, int teamSize) : base(name, age, empId, dept)
        {
            this.teamSize = teamSize;
        }

        public override void DisplayDetails()
        {
            base.DisplayDetails();
            Console.WriteLine("Team Size: " + teamSize);
        }
    }
}
