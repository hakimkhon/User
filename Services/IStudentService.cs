namespace Students.Services;

interface IStudentService
{
    void AddStudent(Student student);
    void AddManyStudent(List<Student> student);
}
