using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoSchool.Models;

public class Schedule
{
    [Key]
    public int Id { get; set; }

    public DateTime Date { get; set; }

    public TimeSpan TimeStart { get; set; }
    public TimeSpan TimeEnd { get; set; }

    [StringLength(50)]
    public string Type { get; set; } = "Теория"; // Теория, Практика

    [StringLength(50)]
    public string? GroupName { get; set; }

    public int? InstructorId { get; set; }

    [ForeignKey("InstructorId")]
    public virtual Instructor? Instructor { get; set; }

    public int? CarId { get; set; }

    [ForeignKey("CarId")]
    public virtual Car? Car { get; set; }

    [StringLength(200)]
    public string? Classroom { get; set; }

    [StringLength(500)]
    public string? Topic { get; set; }

    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
}
