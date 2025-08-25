class Program
{
    static void Main()
    {
        Car car = new Car("Ford", "Runner", 2021);
        car.ShowInfo();
        car.Start();

        Book book = new Book { Title = "Atlas Shrugged", Author = "Ayn Rand", Pages = 221 };
        book.Read();

        Person p = new Person();
        Console.WriteLine("Person: " + p.FirstName + " " + p.LastName + " Age: " + p.Age);

        Calculator calc = new Calculator();
        Console.WriteLine("Add 2 numbers: " + calc.Add(2, 7));
        Console.WriteLine("Add 3 numbers: " + calc.Add(3, 3, 3));
        Console.WriteLine("Add 4 numbers: " + calc.Add(9, 2, 2, 1));

        Counter c = new Counter();
        c.Increase();
        Console.WriteLine("Count is: " + Counter.GetCount());

        Student[] group = new Student[]
        {
            new Student { Name = "Rick", Grade = 60 },
            new Student { Name = "Sourav", Grade = 50 },
            new Student { Name = "Singh", Grade = 63 }
        };
        Student.ShowAll(group);
    }
}
