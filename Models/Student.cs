namespace StudentRosterDbApi.Models;

public class Student
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    // Legacy Week 5 field retained for compatibility with the original roster.
    public string Course { get; set; } = string.Empty;

    public int YearLevel { get; set; }

    // Nullable so existing Week 5 rows can migrate without a missing-parent FK.
    public int? DepartmentId { get; set; }
    public Department? Department { get; set; }

    // Many-to-many relationship.
    public ICollection<Course> Courses { get; set; } = new List<Course>();
}
