namespace ClassDemo.Models;

public class StudentDetailsViewModel
{
    public Student Student { get; set; }
    public IEnumerable<Course> Courses { get; set; }

    public StudentDetailsViewModel(Student student, IEnumerable<Course> courses)
    {
        Student = student;
        Courses = courses;
    }
}

