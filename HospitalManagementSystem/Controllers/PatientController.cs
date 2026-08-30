using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.DTOS.Response;
using HospitalManagementSystem.Exceptions;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Pagination;
using HospitalManagementSystem.Repository.Interfaces;
using HospitalManagementSystem.Services;
using HospitalManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("general")]
public class PatientController : ControllerBase
{
    private readonly IPatientServices _services;
    private readonly IAuthService _authService;
    private readonly IUserRepo _userRepo;
    private readonly IUserServices _userServices;
    private readonly PasswordHasher<User> _passwordHasher;
    public PatientController(
        IPatientServices services,
        IAuthService authService,
        IUserServices userServices,
        IUserRepo userRepo,
        PasswordHasher<User> passwordHasher
        )
    {
        _services = services;
        _authService = authService;
        _userRepo = userRepo;
        _userServices = userServices;
        _passwordHasher = passwordHasher;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<string>> RegisterPatient(
        PatientRequestDTO requestDTO)
    {
        var responseDTO = await _services.CreatePatient(requestDTO);

        LoginRequestDTO userLogin = new()
        {
            Email = requestDTO.Email,
            Password = requestDTO.Password
        };

        string token = await _authService.Login(userLogin);

        return Ok(token);
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Receptionist")]
    public async Task<ActionResult<PageResult<PatientResponseDTO>>> GetPatients(
        [FromQuery] PageParamsPatient pageParams)
    {
        IEnumerable<PatientResponseDTO> patients =
            await _services.GetPatients();

        // Search
        if (!string.IsNullOrWhiteSpace(pageParams.Search))
        {
            patients = patients.Where(p =>
                p.Name.Contains(
                    pageParams.Search,
                    StringComparison.OrdinalIgnoreCase));
        }

        // Sorting
        var allowedSort = new Dictionary<string, Func<PatientResponseDTO, object>>
        {
            ["name"] = p => p.Name,
            ["date"] = p => p.Bookings
                .Max(b => (DateTime?)b.BookingDate)
        };

        if (allowedSort.TryGetValue(
            pageParams.SortBy.ToLower(),
            out var keySelector))
        {
            patients = pageParams.IsDescending
                ? patients.OrderByDescending(keySelector)
                : patients.OrderBy(keySelector);
        }

        // Total items
        var totalItems = patients.Count();

        // Pagination
        var data = patients
            .Skip((pageParams.Page - 1) * pageParams.PageSize)
            .Take(pageParams.PageSize)
            .ToList();

        // Response
        var result = new PageResult<PatientResponseDTO>
        {
            Data = data,
            PageNumber = pageParams.Page,
            PageSize = pageParams.PageSize,
            TotalItems = totalItems
        };

        return Ok(result);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,Receptionist")]
    public async Task<ActionResult> DeletePatient(int id)
    {
        await _services.DeletePatient(id);

        return NoContent();
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,Receptionist")]
    public async Task<ActionResult<PatientResponseDTO>> GetPatientById(int id)
    {
        PatientResponseDTO responseDTO =
            await _services.GetPatientById(id);

        if (responseDTO == null)
            return NotFound();

        return Ok(responseDTO);
    }
    [HttpPut]
    [Authorize(Roles = "Admin,Receptionist,Patient")]
    public async Task<ActionResult> UpdatePatient(
    [FromQuery] int? patientId,
    PatientRequestDTO requestDTO)
    {
        int userId;

        if (User.IsInRole("Patient"))
        {
            userId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!
            );

            var patients = await _services.GetPatients();

            var patient = patients.FirstOrDefault(p => p.UserId == userId);

            if (patient == null)
            {
                throw new NotFoundException("Patient not found.");
            }

            patientId = patient.Id;
        }
        else
        {
            if (!patientId.HasValue)
            {
                return BadRequest("Patient ID is required.");
            }

            var patient = await _services.GetPatientById(patientId.Value);

            if (patient == null)
            {
                throw new NotFoundException("Patient not found.");
            }

            userId = patient.UserId;
        }

        var existingUser = await _userRepo.GetuserByIdAsync(userId);

        if (existingUser == null)
        {
            throw new NotFoundException("User not found.");
        }

        string finalPassword = existingUser.Password;

        if (!string.IsNullOrWhiteSpace(requestDTO.Password))
        {
            finalPassword = _passwordHasher.HashPassword(
                existingUser,
                requestDTO.Password
            );
        }

        UserRequestDTO userRequest = new()
        {
            Email = requestDTO.Email,
            Password = finalPassword,
            Role = existingUser.Role
        };

        await _userServices.UpdateUser(userId, userRequest);

        await _services.UpdatePatient(
            patientId.Value,
            requestDTO
        );

        return NoContent();
    }

    [HttpGet("me")]
    [Authorize(Roles = "Patient")]
    public async Task<ActionResult<PatientResponseDTO>> GetProfile()
    {
        var userIdString = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        int userId = int.Parse(userIdString!);

        var patients = await _services.GetPatients();

        var patient = patients.FirstOrDefault(
            p => p.UserId == userId
        );

        if (patient == null)
            return NotFound();

        return Ok(patient);
    }
}