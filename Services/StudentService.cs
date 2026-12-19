using AutoMapper;
using Microsoft.EntityFrameworkCore;
using StudentRosterDbApi.Data;
using StudentRosterDbApi.DTOs;
using StudentRosterDbApi.Models;

namespace StudentRosterDbApi.Services;

public class StudentService(AppDbContext context, IMapper mapper) : IStudentService
{
    public async Task<List<StudentDto>> GetAllStudentsAsync()
    {
        var students = await context.Students
            .Include(s => s.Department)
            .Include(s => s.Courses)
            .AsNoTracking()
            .ToListAsync();

        return mapper.Map<List<StudentDto>>(students);
    }

    public async Task<StudentDto> CreateStudentAsync(StudentCreateDto dto)
    {
        await using var transaction = await context.Database.BeginTransactionAsync();
        try
        {
            var department = await context.Departments.FindAsync(dto.DepartmentId)
                ?? throw new KeyNotFoundException($"Department {dto.DepartmentId} was not found.");

            var courses = await context.Courses
                .Where(c => dto.CourseIds.Contains(c.Id))
                .ToListAsync();

            if (courses.Count != dto.CourseIds.Distinct().Count())
                throw new KeyNotFoundException("One or more CourseIds were not found.");

            var student = mapper.Map<Student>(dto);
            student.Department = department;
            foreach (var course in courses)
                student.Courses.Add(course);

            context.Students.Add(student);
            context.AuditLogs.Add(new AuditLog
            {
                Action = $"Created student: {student.FirstName} {student.LastName}"
            });

            await context.SaveChangesAsync();
            await transaction.CommitAsync();

            await context.Entry(student).Reference(s => s.Department).LoadAsync();
            await context.Entry(student).Collection(s => s.Courses).LoadAsync();
            return mapper.Map<StudentDto>(student);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<bool> DeleteStudentAsync(int id)
    {
        await using var transaction = await context.Database.BeginTransactionAsync();
        try
        {
            var student = await context.Students
                .Include(s => s.Courses)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student is null)
            {
                await transaction.RollbackAsync();
                return false;
            }

            context.Students.Remove(student);
            context.AuditLogs.Add(new AuditLog
            {
                Action = $"Deleted student: {student.FirstName} {student.LastName} (Id: {student.Id})"
            });

            await context.SaveChangesAsync();
            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
