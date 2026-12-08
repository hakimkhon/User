using Students.Services;

public class StudentService : IStudentService
{
    private List<Student> _students = [];

    private int _nextID = 1;

    public void AddManyStudent(List<Student> students)
    {
        if (students.Count == 0)
            throw new Exception("To'plam bo'sh bo'lmasin");
        else
        {
            foreach (var item in students)
            {
                AddStudent(item);
            }
            Console.WriteLine("Studentlar to'plami qo'shildi");
        }
    }

    public void AddStudent(Student student)
    {
        if (student == null)
            throw new Exception("Student is Null");

        if (string.IsNullOrWhiteSpace(student.Name))
            throw new Exception("Student name is null");
        else
        {
            student.ID = _nextID++;
            _students.Add(student);
            Console.WriteLine($"{student.Name} qo'shildi");
        }
    }
}
