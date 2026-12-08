using Students.Services;

internal class Program
{
    private static void Main(string[] args)
    {
        Student newStudent = new Student("Alisher");
        
        var studentServise = new StudentService();
        studentServise.AddStudent(newStudent);      
    }
}