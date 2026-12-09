
using UMS.BLL.Dto;

namespace BLL.Interfaces;

public interface IRegistrationService
{
    Task<List<RegistrationResponseDto>> GetAllAsync();

    Task<RegistrationResponseDto?> GetByIdAsync(int id);

    Task<List<RegistrationResponseDto>> GetByStudentAsync(
        int studentId);

    Task<RegistrationResponseDto?> SaveAsync(
        RegistrationRequestDto dto);

    Task<bool> DeleteAsync(int id);
}