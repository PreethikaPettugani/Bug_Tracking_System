using BugTrackingSystem.Data;
using BugTrackingSystem.DTOs;
using BugTrackingSystem.Models;
using BugTrackingSystem.Services.Interface;
using Microsoft.EntityFrameworkCore;

namespace BugTrackingSystem.Services 
{
    public class UserService : IUserService
    {
        private readonly BugDbContext _context;

        public UserService(BugDbContext context)
        {
            _context = context;
        }

        public async Task<UserReadDto> CreateUserAsync(UserCreateDto userDto)
        {
            var user = new User
            {
                Username = userDto.Username,
                Role = userDto.Role
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return new UserReadDto
            {
                Id = user.Id,
                Username = user.Username,
                Role = user.Role
            };
        }

        public async Task<UserReadDto?> GetUserByIdAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return null;

            return new UserReadDto
            {
                Id = user.Id,
                Username = user.Username,
                Role = user.Role
            };
        }

        public async Task<IEnumerable<UserReadDto>> GetAllUsersAsync()
        {
            return await _context.Users
                .Select(u => new UserReadDto
                {
                    Id = u.Id,
                    Username = u.Username,
                    Role = u.Role
                })
                .ToListAsync();
        }

        public async Task<UserReadDto?> UpdateUserAsync(int id, UserCreateDto userDto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return null;

            user.Username = userDto.Username;
            user.Role = userDto.Role;

            await _context.SaveChangesAsync();

            return new UserReadDto
            {
                Id = user.Id,
                Username = user.Username,
                Role = user.Role
            };
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return false;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }

    }
}
