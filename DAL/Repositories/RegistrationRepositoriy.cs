
using DAL.Interfaces;

using Microsoft.EntityFrameworkCore;
using UMS.DAL.Data;
using UMS.DAL.Models;

namespace DAL.Repositories;

public class RegistrationRepository
    : IRegistrationRepository
{
    private readonly AppDbContext _context;

    public RegistrationRepository(AppDbContext context)
    {
        _context = context;
    }

    private IQueryable<Registration> GetQuery()
    {
        return _context.Registrations
            .AsNoTracking()
            .Include(r => r.Student)
            .Include(r => r.Course)
            .Include(r => r.Semester);
    }

    public async Task<List<Registration>> GetAllAsync()
    {
        return await GetQuery().ToListAsync();
    }

    public async Task<Registration?> GetByIdAsync(int id)
    {
        return await GetQuery().FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<List<Registration>> GetByStudentAsync(
        int studentId)
    {
        return await GetQuery()
            .Where(r => r.StudentId == studentId)
            .ToListAsync();
    }

    public async Task<Registration?> FindAsync(int id)
    {
        return await _context.Registrations.FindAsync(id);
    }

    public async Task SaveAsync(Registration registration)
    {
        if (registration.Id == 0)
        {
            await _context.Registrations
                .AddAsync(registration);
        }
        else
        {
            _context.Registrations.Update(registration);
        }

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Registration registration)
    {
        _context.Registrations.Remove(registration);

        await _context.SaveChangesAsync();
    }

    public async Task<bool> ReferencesExistAsync(
        int studentId, int courseId, int semesterId)
    {
        return await _context.Students
                   .AnyAsync(s => s.Id == studentId)
            && await _context.Courses
                   .AnyAsync(c => c.Id == courseId)
            && await _context.Semesters
                   .AnyAsync(s => s.Id == semesterId);
    }

    public async Task<bool> ExistsAsync(
        int studentId, int courseId,
        int semesterId, int id)
    {
        return await _context.Registrations.AnyAsync(r =>
            r.StudentId == studentId &&
            r.CourseId == courseId &&
            r.SemesterId == semesterId &&
            r.Id != id);
    }
}