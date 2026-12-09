using Microsoft.AspNetCore.Mvc;
using UMS.BLL.ApiResults;
using UMS.BLL.Dto;
using UMS.BLL.Services;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrationController : ControllerBase
    {
        private readonly IRegistrationService _service;

        public RegistrationController(
            IRegistrationService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var response = await _service.GetAll();

            if (response.Status ==
                ApiResponseCode.NoContent)
            {
                return NoContent();
            }

            return StatusCode(
                (int)response.Status, response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _service.GetById(id);

            return StatusCode(
                (int)response.Status, response);
        }

        [HttpGet("student/{studentId}")]
        public async Task<IActionResult> GetByStudent(
            int studentId)
        {
            var response =
                await _service.GetByStudent(studentId);

            if (response.Status ==
                ApiResponseCode.NoContent)
            {
                return NoContent();
            }

            return StatusCode(
                (int)response.Status, response);
        }

        [HttpPost]
        public async Task<IActionResult> Add(
            RegistrationRequestDto dto)
        {
            var response = await _service.Add(dto);

            if (response.Status ==
                ApiResponseCode.Created &&
                response.Data is RegistrationResponseDto data)
            {
                return CreatedAtAction(
                    nameof(GetById),
                    new { id = data.Id },
                    response);
            }

            return StatusCode(
                (int)response.Status, response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _service.Delete(id);

            if (response.Status ==
                ApiResponseCode.NoContent)
            {
                return NoContent();
            }

            return StatusCode(
                (int)response.Status, response);
        }
    }
}