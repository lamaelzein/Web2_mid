
using BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using UMS.BLL.Dto;

namespace API.Controllers;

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
        var result = await _service.GetAllAsync();

        return Ok(new
        {
            status = 200,
            message = "Success",
            data = result
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);

        if (result == null)
        {
            return NotFound(new
            {
                status = 404,
                message = "Registration not found"
            });
        }

        return Ok(new
        {
            status = 200,
            message = "Success",
            data = result
        });
    }

    [HttpGet("student/{studentId}")]
    public async Task<IActionResult> GetByStudent(
        int studentId)
    {
        var result =
            await _service.GetByStudentAsync(studentId);

        return Ok(new
        {
            status = 200,
            message = "Success",
            data = result
        });
    }

    [HttpPost]
    public async Task<IActionResult> Save(
        RegistrationRequestDto dto)
    {
        try
        {
            var result = await _service.SaveAsync(dto);

            if (result == null)
            {
                return NotFound(new
                {
                    status = 404,
                    message = "Registration not found"
                });
            }

            // Create
            if (dto.Id == 0)
            {
                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.Id },
                    new
                    {
                        status = 201,
                        message = "Registration created",
                        data = result
                    });
            }

            // Update
            return Ok(new
            {
                status = 200,
                message = "Registration updated",
                data = result
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                status = 400,
                message = ex.Message
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                status = 409,
                message = ex.Message
            });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        bool result = await _service.DeleteAsync(id);

        if (!result)
        {
            return NotFound(new
            {
                status = 404,
                message = "Registration not found"
            });
        }

        return NoContent();
    }
}