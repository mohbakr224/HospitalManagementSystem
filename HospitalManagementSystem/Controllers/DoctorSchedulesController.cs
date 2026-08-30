using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.DTOS.Response;
using HospitalManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("general")]
public class DoctorSchedulesController : ControllerBase
{
    private readonly IDoctorSchedulesServices _services;

    public DoctorSchedulesController(IDoctorSchedulesServices services)
    {
        _services = services;
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<DoctorSchedulesResponseDTO>> CreateSchedule(DoctorSchedulesRequestDTO requestDTO)
    {
        var responseDTO = await _services.CreateSchedule(requestDTO);

        return CreatedAtAction(nameof(GetScheduleById), new { id = responseDTO.Id }, responseDTO);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<DoctorSchedulesResponseDTO>>> GetSchedules()
    {
        var response = await _services.GetSchedules();
        return Ok(response);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<DoctorSchedulesResponseDTO>> GetScheduleById(int id)
    {
        var dto = await _services.GetScheduleById(id);
        if (dto == null) return NotFound();
        return Ok(dto);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> UpdateSchedule(int id, DoctorSchedulesRequestDTO requestDTO)
    {
        await _services.UpdateSchedule(id, requestDTO);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> DeleteSchedule(int id)
    {
        await _services.DeleteSchedule(id);
        return NoContent();
    }
}
