using System;
using Services;

public class Department : IDepartmentService
{
    public string Name { get; set; }
    public Instructor Head { get; private set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal Budget { get; set; }
    private List<Course> courses = new List<Course>();

    public void AddCourse(Course course)
    {
        courses.Add(course);
    }

    public void SetDepartmentBudget(decimal budget, DateTime startDate, DateTime endDate)
    {
        Budget = budget;
        StartDate = startDate;
        EndDate = endDate;
    }

    public List<Course> GetCourses() => new List<Course>(courses);

    public void SetDepartmentHead(Instructor head)
    {
        Head = head;
    }
}
