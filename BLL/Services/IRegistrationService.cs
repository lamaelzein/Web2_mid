using UMS.BLL.ApiResults;
using UMS.BLL.Dto;

namespace UMS.BLL.Services
{
    public interface IRegistrationService
    {
        Task<ApiResponse> GetAll();

        Task<ApiResponse> GetById(int id);

        Task<ApiResponse> GetByStudent(int studentId);

        Task<ApiResponse> Add(
            RegistrationRequestDto dto);

        Task<ApiResponse> Delete(int id);
    }
}