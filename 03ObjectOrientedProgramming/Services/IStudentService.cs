using Services;
public interface IStudentService : IPersonService
{
    double GetGPA();
}