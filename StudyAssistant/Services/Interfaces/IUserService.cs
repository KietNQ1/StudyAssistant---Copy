using BE.DTOs.User;
using BE.Repositories;

namespace BE.Services.Interfaces
{
    public interface IUserService
    {
        Task<UserResponseDto> GetUser(int id);
        Task<IEnumerable<UserResponseDto>> GetUsers();
        Task<UserResponseDto> CreateUser(UserCreateDto dto);
        Task<bool> UpdateUser(int id, UserUpdateDto dto);
        Task<bool> DeleteUser(int id);
    }
}
