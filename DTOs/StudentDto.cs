namespace StudentRosterDbApi.DTOs;

public class StudentDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int YearLevel { get; set; }
    public int? DepartmentId { get; set; }
    public string DepartmentName { get; set; } = "Unassigned";
    public List<string> Courses { get; set; } = new();
}
