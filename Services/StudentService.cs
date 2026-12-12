using Students.Services;

public class StudentService : IStudentService
{
    private List<Student> _students = [];

    private int _nextID = 1;

    public void AddManyStudent(List<Student> students)
    {
        if (students == null || students.Count == 0)
            throw new Exception("To'plam bo'sh bo'lmasin");

        foreach (var student in students)
        {
            AddStudent(student);
        }

        Console.WriteLine($"Jami {students.Count} ta student qo'shildi");
    }

    public void AddStudent(Student student)
    {
        if (student == null)
        {
            Console.WriteLine("Student mavjud emas!");
            return;
        }

        if (string.IsNullOrWhiteSpace(student.Name))
        {
            Console.WriteLine("Student ismi bo'sh bo'lmasin!");
            return;
        }

        student.Name = student.Name.Trim();
        student.ID = _nextID++;

        _students.Add(student);

        Console.WriteLine($"{student.Name} qo'shildi");
    }

    public void DeleteStudent(int id)
    {
        throw new NotImplementedException();
    }

    public void ShowStudents()
    {
        if (_students.Count == 0)
        {
            Console.WriteLine("Talabalar ro'yxati bo'sh!");
            return;
        }

        Console.WriteLine("\nTALABALAR RO'YXATI");
        Console.WriteLine("------------------------------");

        foreach (var student in _students)
        {
            Console.WriteLine($"{student.ID}. {student.Name}");
        }

        Console.WriteLine("------------------------------");
        Console.WriteLine($"Jami talabalar: {_students.Count} ta");
    }

    public void UpdateStudent(int id, string name)
    {
        throw new NotImplementedException();
    }
}
