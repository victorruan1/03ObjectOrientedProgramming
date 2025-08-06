using System;
using Services;
public class Student : Person, IStudentService
{
    private Dictionary<Course, char> courseGrades = new Dictionary<Course, char>();

    public Student(string firstName, string lastName, DateTime dateOfBirth, decimal baseSalary) : base(firstName, lastName, dateOfBirth, baseSalary)
    {
    }

    public void Enroll(Course course, char grade)
    {
        courseGrades[course] = grade;
        course.EnrollStudent(this);
    }

    public double GetGPA()
    {
        if (courseGrades.Count == 0) return 0.0;

        double totalPoints = 0.0;
        foreach (var grade in courseGrades.Values)
        {
            totalPoints += grade;
            switch (grade)
            {
                case 'A':
                    totalPoints += 4.0;
                    break;
                case 'B':
                    totalPoints += 3.0;
                    break;
                case 'C':
                    totalPoints += 2.0;
                    break;
                case 'D':
                    totalPoints += 1.0;
                    break;
                case 'F':
                    totalPoints += 0.0;
                    break;
                default:
                    totalPoints += 0.0;
                    break;
            }
        }
        return totalPoints / courseGrades.Count;
    }
}