using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.DTOS.Response;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Pagination;
using HospitalManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("general")]
public class DoctorController : ControllerBase
{
    private readonly IDoctorServices _services;

    public DoctorController(IDoctorServices services)
    {
        _services = services;
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<DoctorResponseDTO>> CreateDoctor(
        DoctorRequestDTO requestDTO)
    {
        var responseDTO = await _services.CreateDoctor(requestDTO);

        return CreatedAtAction(
            nameof(GetDoctorById),
            new { id = responseDTO.Id },
            responseDTO
        );
    }

    [HttpGet("me")]
    [Authorize(Roles = "Doctor")]
    public async Task<ActionResult<DoctorResponseDTO>> GetMyProfile()
    {
        int userId = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );

        var doctors = await _services.GetAllDoctors();

        var doctor = doctors.FirstOrDefault(
            d => d.UserId == userId
        );

        if (doctor == null)
            return NotFound();

        return Ok(doctor);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<DoctorResponseDTO>> GetDoctorById(int id)
    {
        var responseDTO = await _services.GetDoctorById(id);

        if (responseDTO == null)
            return NotFound();

        return Ok(responseDTO);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<PageResult<DoctorResponseDTO>>> GetDoctors(
        [FromQuery] PageParams pageParams)
    {
        var responseDTO = await _services.GetAllDoctors();

        // Search
        if (!string.IsNullOrWhiteSpace(pageParams.Search.ToLower()))
        {
            responseDTO = responseDTO.Where(d =>
                d.Name.ToLower().Contains(
                    pageParams.Search,
                    StringComparison.OrdinalIgnoreCase));
        }

        // Filter by Department
        if (!string.IsNullOrWhiteSpace(pageParams.Department))
        {
            responseDTO = responseDTO.Where(d =>
                d.DepartmentName.Equals(
                    pageParams.Department,
                    StringComparison.OrdinalIgnoreCase));
        }
        // Sorting
        var allowedSort = new Dictionary<string, Func<DoctorResponseDTO, object>>
        {
            ["name"] = d => d.Name,
            ["price"] = d => d.ConsultationFee,
            ["experience"] = d => d.YearsOfExperience
        };

        if (allowedSort.TryGetValue(
            pageParams.SortBy.ToLower(),
            out var keySelector))
        {
            responseDTO = pageParams.IsDescending
                ? responseDTO.OrderByDescending(keySelector)
                : responseDTO.OrderBy(keySelector);
        }

        // Pagination
        var totalItems = responseDTO.Count();

        var data = responseDTO
            .Skip((pageParams.Page - 1) * pageParams.PageSize)
            .Take(pageParams.PageSize)
            .ToList();

        // Result
        var result = new PageResult<DoctorResponseDTO>
        {
            Data = data,
            PageNumber = pageParams.Page,
            PageSize = pageParams.PageSize,
            TotalItems = totalItems
        };

        return Ok(result);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> UpdateDoctor(
        int id,
        DoctorRequestDTO requestDTO)
    {
        await _services.UpdateDoctor(id, requestDTO);

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> DeleteDoctor(int id)
    {
        await _services.DeleteDoctor(id);

        return NoContent();
    }
}