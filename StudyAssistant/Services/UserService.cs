using AutoMapper;
using BE.DTOs.User;
using BE.Models;
using BE.Repositories.Interfaces;
using BE.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BE.Services
{
    public class UserService : IUserService
    {    
        private readonly IUserRepository _repo;
        private readonly IMapper _mapper;
        public UserService(IUserRepository repo, IMapper mapper) {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task<UserResponseDto> CreateUser(UserCreateDto dto)
        {
            var user = _mapper.Map<User>(dto);

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var created = await _repo.AddAsync(user);

            return _mapper.Map<UserResponseDto>(created);
             
        }
       
        public async Task<bool> DeleteUser(int id)
        {
          return  await _repo.DeleteUser(id);
            

        }

        public async Task<UserResponseDto?> GetUser(int id)
        {
           var user= await _repo.GetByIdAsyn(id);
           return _mapper.Map<UserResponseDto>(user);
            
        }

        public async Task<IEnumerable<UserResponseDto>> GetUsers()
        {
            var users = await _repo.GetAllAsync();
            return _mapper.Map<IEnumerable<UserResponseDto>>(users);
        }

        public async Task<bool> UpdateUser(int id, UserUpdateDto dto)
        {
            var user = await _repo.GetByIdAsyn(id);
            if (user == null) return false;
            _mapper.Map(dto, user);
            user.UpdatedAt = DateTime.UtcNow;
            await _repo.UpdateUser(user);
            return true;
        }
    }
}
