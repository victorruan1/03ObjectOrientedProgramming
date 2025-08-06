using Services;

public interface IInstructorService : IPersonService
{
    int GetYearsOfExperience();
    void SetAsHeadOfDepartment(Department department);

}