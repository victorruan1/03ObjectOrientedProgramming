public interface IDepartmentService
{
    void AddCourse(Course course);
    List<Course> GetCourses();
    void SetDepartmentHead(Instructor head);
    void SetDepartmentBudget(decimal budget, DateTime startDate, DateTime endDate);
   
}