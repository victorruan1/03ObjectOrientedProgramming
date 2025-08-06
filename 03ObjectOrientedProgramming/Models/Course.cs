public class Course : ICourseService
{
    public Course(string courseName, int creditHours)
    {
        CourseName = courseName;
        CreditHours = creditHours;
        _enrolledStudents = new List<Student>();
    }

    public string CourseName { get; }
    public int CreditHours { get; }
    private List<Student> _enrolledStudents;
    public string Name { get; set; }
    private List<Student> _students = new List<Student>();

    public void EnrollStudent(Student student)
    {
        if (!_students.Contains(student))
        {
            _students.Add(student);
        }
    }

    public List<Student> GetEnrolledStudents() => new List<Student>(_students);
}
