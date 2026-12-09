using Microsoft.EntityFrameworkCore;
using UMS.DAL.Data;
using UMS.DAL.Models;

namespace UMS.DAL.Repositories
{
    public class RegistrationRepository
        : IRegistrationRepository
    {
        private readonly AppDbContext _context;

        public RegistrationRepository(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Registration>> GetAll()
        {
            return await _context.Registrations
                .Include(r => r.Student)
                .Include(r => r.Course)
                .Include(r => r.Semester)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Registration?> GetById(int id)
        {
            return await _context.Registrations
                .Include(r => r.Student)
                .Include(r => r.Course)
                .Include(r => r.Semester)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<List<Registration>> GetByStudent(
            int studentId)
        {
            return await _context.Registrations
                .Include(r => r.Student)
                .Include(r => r.Course)
                .Include(r => r.Semester)
                .Where(r => r.StudentId == studentId)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<bool> StudentExists(int id)
        {
            return await _context.Students
                .AnyAsync(s => s.Id == id);
        }

        public async Task<bool> CourseExists(int id)
        {
            return await _context.Courses
                .AnyAsync(c => c.Id == id);
        }

        public async Task<bool> SemesterExists(int id)
        {
            return await _context.Semesters
                .AnyAsync(s => s.Id == id);
        }

        public async Task<bool> RegistrationExists(
            Registration registration)
        {
            return await _context.Registrations.AnyAsync(r =>
                r.StudentId == registration.StudentId &&
                r.CourseId == registration.CourseId &&
                r.SemesterId == registration.SemesterId);
        }

        public async Task Add(Registration registration)
        {
            _context.Registrations.Add(registration);
            await Save();
        }

        public async Task Delete(Registration registration)
        {
            _context.Registrations.Remove(registration);
            await Save();
        }

        public async Task Save()
        {
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException(
                    "Database save failed", ex);
            }
        }
    }
}