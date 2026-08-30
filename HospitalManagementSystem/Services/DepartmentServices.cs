using AutoMapper;
using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.DTOS.Response;
using HospitalManagementSystem.Exceptions;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Repository.Interfaces;
using HospitalManagementSystem.Services.Interfaces;

namespace HospitalManagementSystem.Services
{
    public class DepartmentServices : IDepartmentServices
    {
        private readonly IDepartmentRepo _repo;
        private readonly IMapper _mapper;

        public DepartmentServices(
            IDepartmentRepo repo,
            IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<DepartmentResponseDTO> CreateDepartment(
            DepartmentRequestDTO requestDTO)
        {
            Department department = _mapper.Map<Department>(requestDTO);

            Department createdDepartment =
                await _repo.CreateDepartmentAsync(department);

            return _mapper.Map<DepartmentResponseDTO>(createdDepartment);
        }

        public async Task DeleteDepartment(int id)
        {
            Department? department =
                await _repo.GetDepartmentByIdAsync(id);

            if (department == null)
            {
                throw new NotFoundException("The department id is not found");
            }

            await _repo.DeleteDepartmentAsync(id);
        }

        public async Task<IEnumerable<DepartmentResponseDTO>> GetAllDepartments()
        {
            IEnumerable<Department> departments =
                await _repo.GetDepartmentsAsync();

            return _mapper.Map<IEnumerable<DepartmentResponseDTO>>(departments);
        }

        public async Task<DepartmentResponseDTO> GetDepartmentById(int id)
        {
            Department? department =
                await _repo.GetDepartmentByIdAsync(id);

            if (department == null)
            {
                throw new NotFoundException("The department id is not found");
            }

            return _mapper.Map<DepartmentResponseDTO>(department);
        }

        public async Task UpdateDepartment(
            int id,
            DepartmentRequestDTO requestDTO)
        {
            Department? department =
                await _repo.GetDepartmentByIdAsync(id);

            if (department == null)
            {
                throw new NotFoundException("The department id is not found");
            }

            _mapper.Map(requestDTO, department);

            await _repo.UpdateDepartmentsAsync(department);
        }
    }
}