using System;

namespace Lab2
{
    class Person
    {
        private string name;
        private int age;

        public Person(string name, int age)
        {
            this.name = name;
            this.age = age;
        }

        // Overloeded constructor with only name
        public Person(string name)
        {
            this.name = name;
            this.age = 18; // default age
        }

        // method for name getter
        public string GetName()
        {
            return name;
        }

        // method for name setter
        public void SetName(string newName)
        {
            name = newName;
        }

        public int GetAge()
        {
            return age;
        }

        public void SetAge(int newAge)
        {
            age = newAge;
        }

        // will change in child class
        public virtual void DisplayDetails()
        {
            Console.WriteLine("Name: " + name + ", Age: " + age);
        }
    }
}
