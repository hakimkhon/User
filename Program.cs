using Students.Services;

internal class Program
{
    private static void Main(string[] args)
    {
        IStudentService studentService = new StudentService();

        StudentMenu studentMenu = new StudentMenu(studentService);

        studentMenu.Run();
    }
}