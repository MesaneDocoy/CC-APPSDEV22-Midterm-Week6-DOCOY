using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentRosterDbApi.DTOs;
using StudentRosterDbApi.Services;

namespace StudentRosterDbApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StudentsController(IStudentService studentService) : ControllerBase
{
    /// <summary>Returns students. A valid JWT is required.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<StudentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<StudentDto>>> GetAllStudents()
        => Ok(await studentService.GetAllStudentsAsync());

    /// <summary>Creates a student and writes an audit record in the same transaction.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(StudentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<StudentDto>> CreateStudent([FromBody] StudentCreateDto dto)
    {
        var created = await studentService.CreateStudentAsync(dto);
        return CreatedAtAction(nameof(GetAllStudents), new { id = created.Id }, created);
    }

    /// <summary>Deletes a student. Admin role required.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteStudent(int id)
    {
        var deleted = await studentService.DeleteStudentAsync(id);
        return deleted ? NoContent() : NotFound(new { message = $"Student {id} was not found." });
    }
}
