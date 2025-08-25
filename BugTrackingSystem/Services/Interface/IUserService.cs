using BugTrackingSystem.DTOs;

namespace BugTrackingSystem.Services.Interface
{
    public interface IUserService
    {
        Task<UserReadDto> CreateUserAsync(UserCreateDto userDto);
        Task<UserReadDto?> GetUserByIdAsync(int id);
        Task<IEnumerable<UserReadDto>> GetAllUsersAsync();
        Task<UserReadDto?> UpdateUserAsync(int id, UserCreateDto userDto);
        Task<bool> DeleteUserAsync(int id);
    }
}
