using UMS.DAL.Models;

namespace UMS.DAL.Repositories
{
    public interface IRegistrationRepository
    {
        Task<List<Registration>> GetAll();

        Task<Registration?> GetById(int id);

        Task<List<Registration>> GetByStudent(
            int studentId);

        Task<bool> StudentExists(int id);

        Task<bool> CourseExists(int id);

        Task<bool> SemesterExists(int id);

        Task<bool> RegistrationExists(
            Registration registration);

        Task Add(Registration registration);

        Task Delete(Registration registration);

        Task Save();
    }
}