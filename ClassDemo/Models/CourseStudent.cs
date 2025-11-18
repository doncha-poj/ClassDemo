using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ClassDemo.Models;

//[PrimaryKey("CourseId", "StudentId")]
public class CourseStudent
{
    [Key]
    public int Id { get; set; }

    [ForeignKey("Course")]
    public int CourseId { get; set; }

    public Course? Course { get; set; }

    [ForeignKey("Student")]
    public int StudentId { get; set; }

    public Student? Student { get; set; }
}

