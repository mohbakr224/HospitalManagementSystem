using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.DTOS.Response;
using HospitalManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("general")]
public class ReceptionistController : ControllerBase
{
    private readonly IReceptionistServices _services;

    public ReceptionistController(IReceptionistServices services)
    {
        _services = services;
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ReceptionistResponseDTO>> CreateReceptionist(ReceptionistRequestDTO requestDTO)
    {
        var responseDTO = await _services.CreateReceptionist(requestDTO);
        return CreatedAtAction(nameof(GetReceptionistById), new { id = responseDTO.Id }, responseDTO);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<ReceptionistResponseDTO>>> GetReceptionists()
    {
        var list = await _services.GetReceptionists();
        return Ok(list);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ReceptionistResponseDTO>> GetReceptionistById(int id)
    {
        var dto = await _services.GetReceptionistById(id);
        if (dto == null) return NotFound();
        return Ok(dto);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> DeleteReceptionist(int id)
    {
        await _services.DeleteReceptionist(id);
        return NoContent();
    }
}
