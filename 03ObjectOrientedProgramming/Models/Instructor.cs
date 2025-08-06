using System;
using Services;

public class Instructor : Person, IInstructorService
{
    public DateTime JoinDate { get; set; }
    public Department Department { get; set; }
    public int Salary { get; set; }

    public Instructor(
        string firstName,
        string lastName,
        DateTime dateOfBirth,
        DateTime joinDate,
        decimal baseSalary
    )
        : base(firstName, lastName, dateOfBirth, baseSalary)
    {
        JoinDate = joinDate;
    }

    public int GetYearsOfExperience()
    {
        if (JoinDate == DateTime.MinValue)
            return 0;

        return DateTime.Now.Year - JoinDate.Year;
    }

    public override decimal CalculateSalary()
    {
        return Salary + (GetYearsOfExperience() * 1000);
    }

    public void SetAsHeadOfDepartment(Department department)
    {
        department.SetDepartmentHead(this);
        Department = department;
    }
}
