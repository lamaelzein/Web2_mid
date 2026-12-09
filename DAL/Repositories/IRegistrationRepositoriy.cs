
using UMS.DAL.Models;

namespace DAL.Interfaces;

public interface IRegistrationRepository
{
    Task<List<Registration>> GetAllAsync();

    Task<Registration?> GetByIdAsync(int id);

    Task<List<Registration>> GetByStudentAsync(
        int studentId);

    Task<Registration?> FindAsync(int id);

    Task SaveAsync(Registration registration);

    Task DeleteAsync(Registration registration);

    Task<bool> ReferencesExistAsync(
        int studentId, int courseId, int semesterId);

    Task<bool> ExistsAsync(
        int studentId, int courseId,
        int semesterId, int id);
}