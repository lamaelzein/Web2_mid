
using BLL.Interfaces;
using DAL.Interfaces;

using UMS.BLL.Dto;
using UMS.DAL.Models;

namespace BLL.Services;

public class RegistrationService : IRegistrationService
{
    private readonly IRegistrationRepository _repository;

    public RegistrationService(
        IRegistrationRepository repository)
    {
        _repository = repository;
    }

    private RegistrationResponseDto Map(Registration r)
    {
        return new RegistrationResponseDto
        {
            Id = r.Id,

            StudentId = r.StudentId,
            StudentName = r.Student.Name,

            CourseId = r.CourseId,
            CourseName = r.Course.Name,

            SemesterId = r.SemesterId,
            SemesterName = r.Semester.Name
        };
    }

    public async Task<List<RegistrationResponseDto>>
        GetAllAsync()
    {
        var registrations =
            await _repository.GetAllAsync();

        return registrations.Select(r => Map(r)).ToList();
    }

    public async Task<RegistrationResponseDto?>
        GetByIdAsync(int id)
    {
        var registration =
            await _repository.GetByIdAsync(id);

        if (registration == null)
            return null;

        return Map(registration);
    }

    public async Task<List<RegistrationResponseDto>>
        GetByStudentAsync(int studentId)
    {
        var registrations =
            await _repository.GetByStudentAsync(studentId);

        return registrations.Select(r => Map(r)).ToList();
    }

    public async Task<RegistrationResponseDto?> SaveAsync(
        RegistrationRequestDto dto)
    {
        if (dto.Id < 0)
            throw new ArgumentException("Invalid ID");

        Registration registration;

        // Create
        if (dto.Id == 0)
        {
            registration = new Registration();
        }

        // Update
        else
        {
            var existing =
                await _repository.FindAsync(dto.Id);

            if (existing == null)
                return null;

            registration = existing;
        }

        bool valid = await _repository.ReferencesExistAsync(
            dto.StudentId,
            dto.CourseId,
            dto.SemesterId);

        if (!valid)
        {
            throw new ArgumentException(
                "Invalid student, course or semester");
        }

        bool exists = await _repository.ExistsAsync(
            dto.StudentId,
            dto.CourseId,
            dto.SemesterId,
            dto.Id);

        if (exists)
        {
            throw new InvalidOperationException(
                "Student is already registered");
        }

        registration.StudentId = dto.StudentId;
        registration.CourseId = dto.CourseId;
        registration.SemesterId = dto.SemesterId;

        await _repository.SaveAsync(registration);

        var result = await _repository.GetByIdAsync(
            registration.Id);

        return result == null ? null : Map(result);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var registration =
            await _repository.FindAsync(id);

        if (registration == null)
            return false;

        await _repository.DeleteAsync(registration);

        return true;
    }
}