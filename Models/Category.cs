using System.ComponentModel.DataAnnotations;

namespace AutoSchool.Models;

public class Category
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(10)]
    public string Name { get; set; } = string.Empty; // A, B, C

    [StringLength(500)]
    public string? Description { get; set; }

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
}
