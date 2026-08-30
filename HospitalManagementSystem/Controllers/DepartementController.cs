using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.DTOS.Response;
using HospitalManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HospitalManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [EnableRateLimiting("general")]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentServices _services;

        public DepartmentController(IDepartmentServices services)
        {
            _services = services;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<DepartmentResponseDTO>>> GetDepartments()
        {
            var responseDTOs = await _services.GetAllDepartments();

            return Ok(responseDTOs);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<DepartmentResponseDTO>> GetDepartmentById(int id)
        {
            var responseDTO = await _services.GetDepartmentById(id);

            if (responseDTO == null)
                return NotFound();

            return Ok(responseDTO);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<DepartmentResponseDTO>> CreateDepartment(
            DepartmentRequestDTO requestDTO)
        {
            var responseDTO =
                await _services.CreateDepartment(requestDTO);

            return CreatedAtAction(
                nameof(GetDepartmentById),
                new { id = responseDTO.ID },
                responseDTO
            );
        }
        [HttpDelete]
        [Authorize(Roles = "Admin")]
        [HttpDelete]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeleteDepartment(int id)
        {
            await _services.DeleteDepartment(id);

            return NoContent();
        }
    }
}
