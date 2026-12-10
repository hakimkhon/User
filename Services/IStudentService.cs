namespace Students.Services;

public interface IStudentService
{
    void AddStudent(Student student);

    void AddManyStudent(List<Student> student);

    void ShowStudents();
}
