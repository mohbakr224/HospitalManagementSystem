using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.DTOS.Response;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
[EnableRateLimiting("general")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _services;

    public AdminController(IAdminService services)
    {
        _services = services;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AdminResponseDTO>>> GetAllAdmins()
    {
        var response = await _services.GetAdmins();

        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<AdminResponseDTO>> CreateAdmin(
        AdminRequestDTO requestDTO)
    {
        var adminResponseDTO =
            await _services.CreateAdmin(requestDTO);

        return CreatedAtAction(
            nameof(GetAdminById),
            new { id = adminResponseDTO.Id },
            adminResponseDTO
        );
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AdminResponseDTO>> GetAdminById(int id)
    {
        var response = await _services.GetAdminsbyId(id);

        if (response == null)
            return NotFound();

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteAdmin(int id)
    {
        await _services.DeleteAdmin(id);

        return NoContent();
    }

    [HttpGet("me")]
    public async Task<ActionResult<AdminResponseDTO>> GetCurrentAdmin()
    {
        var userid = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        IEnumerable<AdminResponseDTO> admins =await _services.GetAdmins();
        AdminResponseDTO? adminResponseDTO = admins.FirstOrDefault(ud => ud.UserId == userid);

        if (adminResponseDTO == null)
            return NotFound();

        return Ok(adminResponseDTO);
    }
}