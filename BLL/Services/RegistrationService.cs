using UMS.BLL.ApiResults;
using UMS.BLL.Dto;
using UMS.DAL.Models;
using UMS.DAL.Repositories;

namespace UMS.BLL.Services
{
    public class RegistrationService
        : IRegistrationService
    {
        private readonly IRegistrationRepository
            _repository;

        public RegistrationService(
            IRegistrationRepository repository)
        {
            _repository = repository;
        }

        private RegistrationResponseDto Map(
            Registration registration)
        {
            return new RegistrationResponseDto
            {
                Id = registration.Id,
                StudentId = registration.StudentId,
                StudentName = registration.Student.Fname
                    + " " + registration.Student.Lname,

                CourseId = registration.CourseId,
                CourseName = registration.Course.Name,

                SemesterId = registration.SemesterId,
                SemesterName = registration.Semester.Name
            };
        }

        public async Task<ApiResponse> GetAll()
        {
            var registrations = await _repository.GetAll();

            if (!registrations.Any())
            {
                return new ApiResponse(
                    null,
                    "No registrations",
                    ApiResponseCode.NoContent);
            }

            var data = registrations.Select(r => Map(r))
                .ToList();

            return new ApiResponse(
                data,
                "Success",
                ApiResponseCode.Success);
        }

        public async Task<ApiResponse> GetById(int id)
        {
            var registration =
                await _repository.GetById(id);

            if (registration == null)
            {
                return new ApiResponse(
                    null,
                    "Registration not found",
                    ApiResponseCode.NotFound);
            }

            return new ApiResponse(
                Map(registration),
                "Success",
                ApiResponseCode.Success);
        }

        public async Task<ApiResponse> GetByStudent(
            int studentId)
        {
            if (!await _repository.StudentExists(studentId))
            {
                return new ApiResponse(
                    null,
                    "Student not found",
                    ApiResponseCode.NotFound);
            }

            var registrations =
                await _repository.GetByStudent(studentId);

            if (!registrations.Any())
            {
                return new ApiResponse(
                    null,
                    "No registrations",
                    ApiResponseCode.NoContent);
            }

            var data = registrations.Select(r => Map(r))
                .ToList();

            return new ApiResponse(
                data,
                "Success",
                ApiResponseCode.Success);
        }

        public async Task<ApiResponse> Add(
            RegistrationRequestDto dto)
        {
            if (!await _repository.StudentExists(
                dto.StudentId))
            {
                return new ApiResponse(
                    null,
                    "Student does not exist",
                    ApiResponseCode.BadRequest);
            }

            if (!await _repository.CourseExists(
                dto.CourseId))
            {
                return new ApiResponse(
                    null,
                    "Course does not exist",
                    ApiResponseCode.BadRequest);
            }

            if (!await _repository.SemesterExists(
                dto.SemesterId))
            {
                return new ApiResponse(
                    null,
                    "Semester does not exist",
                    ApiResponseCode.BadRequest);
            }

            var registration = new Registration
            {
                StudentId = dto.StudentId,
                CourseId = dto.CourseId,
                SemesterId = dto.SemesterId
            };

            if (await _repository.RegistrationExists(
                registration))
            {
                return new ApiResponse(
                    null,
                    "Student already registered",
                    ApiResponseCode.BadRequest);
            }

            await _repository.Add(registration);

            var result = await _repository.GetById(
                registration.Id);

            return new ApiResponse(
                Map(result!),
                "Registration created",
                ApiResponseCode.Created);
        }

        public async Task<ApiResponse> Delete(int id)
        {
            var registration =
                await _repository.GetById(id);

            if (registration == null)
            {
                return new ApiResponse(
                    null,
                    "Registration not found",
                    ApiResponseCode.NotFound);
            }

            await _repository.Delete(registration);

            return new ApiResponse(
                null,
                "Registration deleted",
                ApiResponseCode.NoContent);
        }
    }
}