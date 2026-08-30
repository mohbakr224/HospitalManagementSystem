using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.DTOS.Response;
using HospitalManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("general")]
public class MedicalRecordController : ControllerBase
{
    private readonly IMedicalRecordServices _services;

    public MedicalRecordController(IMedicalRecordServices services)
    {
        _services = services;
    }

    [HttpPost]
    [Authorize(Roles = "Doctor")]
    public async Task<ActionResult<MedicalRecordResponseDTO>> CreateMedicalRecord(MedicalRecordRequestDTO requestDTO)
    {
        var responseDTO = await _services.CreateMedicalRecord(requestDTO);
        return CreatedAtAction(nameof(GetMedicalRecordById), new { id = responseDTO.Id }, responseDTO);
    }

    [HttpGet]
    [Authorize(Roles = "Doctor,Receptionist")]
    public async Task<ActionResult<IEnumerable<MedicalRecordResponseDTO>>> GetMedicalRecords()
    {
        var list = await _services.GetMedicalRecords();
        return Ok(list);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Doctor,Receptionist")]
    public async Task<ActionResult<MedicalRecordResponseDTO>> GetMedicalRecordById(int id)
    {
        var dto = await _services.GetMedicalRecordById(id);
        if (dto == null) return NotFound();
        return Ok(dto);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Doctor")]
    public async Task<ActionResult> UpdateMedicalRecord(int id, MedicalRecordRequestDTO requestDTO)
    {
        await _services.UpdateMedicalRecord(id, requestDTO);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Doctor")]
    public async Task<ActionResult> DeleteMedicalRecord(int id)
    {
        await _services.DeleteMedicalRecord(id);
        return NoContent();
    }
}
