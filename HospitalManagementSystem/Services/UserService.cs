using AutoMapper;
using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.DTOS.Response;
using HospitalManagementSystem.Exceptions;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Repository;
using HospitalManagementSystem.Repository.Interfaces;
using HospitalManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
namespace HospitalManagementSystem.Services
{
    public class UserService : IUserServices
    {
        private readonly IUserRepo _userRepo;
        private readonly IMapper _mapper;
        private readonly PasswordHasher<User> _passwordHasher=new();
        public UserService(IUserRepo userRepo ,IMapper mapper ) 
        { 
         _userRepo = userRepo;
          _mapper = mapper;
        
        }

        public Task<bool> EmailExistsAsync(string email)
        {
            return _userRepo.EmailExistsAsync(email);
        }


        public async Task<UserResponseDTO> CreateUser(UserRequestDTO userRequestDTO)
        {   bool emailExists = await EmailExistsAsync(userRequestDTO.Email);
            if(emailExists)
            {
                throw new ConflictException("Email already exists.");
            }

            User user = _mapper.Map<User>(userRequestDTO);
            user.Password = _passwordHasher.HashPassword(user, userRequestDTO.Password);
            User userrepo = await _userRepo.CreateuserAsync(user);
            UserResponseDTO response = _mapper.Map<UserResponseDTO>(userrepo);
            return response;

        }

        public async Task DeleteUser(int id)
        {
            User? user = await _userRepo.GetuserByIdAsync(id);
            if (user == null) 
            {
                throw new NotFoundException("the user isnot found");
            }
            await _userRepo.DeleteUserAsync(id);

        }

      
        public async Task<IEnumerable<UserResponseDTO>> GetUsersAsync()
        {
            IEnumerable<User> users = await _userRepo.GetUsersAsync();

            return _mapper.Map<IEnumerable<UserResponseDTO>>(users);
        }

        public async Task<UserResponseDTO> GetUsersByidAsync(int id)
        {
      
            User? users = await _userRepo.GetuserByIdAsync( id) ;
            if(users == null) { throw new NotFoundException("user not found"); }

            return _mapper.Map<UserResponseDTO>(users);
        }

        public async Task UpdateUser(int id, UserRequestDTO userRequestDTO)
        {
            User? user = await _userRepo.GetuserByIdAsync(id);
            if (user == null) { throw new NotFoundException("user not found");}
            User user1 = _mapper.Map(userRequestDTO,user);
            await  _userRepo.UpdateUserAsync(user1);
        }
    }
}
