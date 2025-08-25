public class Student
{
    public string Name;
    public int Grade;

    public static void ShowAll(Student[] list)
    {
        foreach (var student in list)
        {
            Console.WriteLine("Student: " + student.Name + " Grade: " + student.Grade);
        }
    }
}
