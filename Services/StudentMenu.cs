using Students.Services;

public class StudentMenu
{
    private readonly IStudentService _studentService;

    public StudentMenu(IStudentService studentService)
    {
        _studentService = studentService;
    }

    public void Run()
    {
        while (true)
        {
            Console.WriteLine("\n==============================");
            Console.WriteLine("TALABALARNI BOSHQARISH TIZIMI");
            Console.WriteLine("==============================");
            Console.WriteLine("1. Bitta talaba qo'shish");
            Console.WriteLine("2. Talabalar to'plamini qo'shish");
            Console.WriteLine("3. Talabalar ro'yxatini ko'rish");
            Console.WriteLine("4. Dasturdan chiqish");

            Console.Write("Amalni tanlang: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddStudent();
                    break;

                case "2":
                    AddManyStudent();
                    break;

                case "3":
                    _studentService.ShowStudents();
                    break;

                case "4":
                case null:
                    Console.WriteLine("Dastur yakunlandi!");
                    return;

                default:
                    Console.WriteLine("Noto'g'ri tanlov!");
                    break;
            }
        }
    }

    private void AddStudent()
    {
        Console.Write("Talabaning ismini kiriting: ");

        var name = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Ism bo'sh bo'lmasin!");
            return;
        }

        Student student = new Student(name);

        _studentService.AddStudent(student);
    }

    private void AddManyStudent()
    {
        List<Student> students = [];

        Console.WriteLine("Talabalar ismini kiriting.");
        Console.WriteLine("Tugatish uchun 0 kiriting.");

        while (true)
        {
            Console.Write("Talabaning ismi: ");

            var name = Console.ReadLine();

            if (name == null || name.Trim() == "0")
                break;

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Ism bo'sh bo'lmasin!");
                continue;
            }

            students.Add(new Student(name));
        }

        if (students.Count == 0)
        {
            Console.WriteLine("Hech qanday talaba kiritilmadi!");
            return;
        }

        _studentService.AddManyStudent(students);
    }
}