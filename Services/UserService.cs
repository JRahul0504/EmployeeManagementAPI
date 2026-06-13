using EmployeeManagementAPI.Interfaces;
using EmployeeManagementAPI.Models;

namespace EmployeeManagementAPI.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync()
    {
        return await _userRepository.GetAllAsync();
    }

    public async Task<User?> GetUserByIdAsync(int id)
    {
        ValidateId(id);
        return await _userRepository.GetByIdAsync(id);
    }

    public async Task<User> CreateUserAsync(User user)
    {
        ArgumentNullException.ThrowIfNull(user);

        await _userRepository.AddAsync(user);
        await _userRepository.SaveAsync();

        return user;
    }

    public async Task<User?> UpdateUserAsync(int id, User user)
    {
        ValidateId(id);

        var existingUser = await _userRepository.GetByIdAsync(id);

        if (existingUser == null)
        {
            return null;
        }

        existingUser.Username = user.Username;
        existingUser.Email = user.Email;
        existingUser.Role = user.Role;

        await _userRepository.UpdateAsync(existingUser);
        await _userRepository.SaveAsync();

        return existingUser;
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        ValidateId(id);

        var user = await _userRepository.GetByIdAsync(id);

        if (user is null)
        {
            return false;
        }

        await _userRepository.DeleteAsync(id);
        await _userRepository.SaveAsync();

        return true;
    }

    private static void ValidateId(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Id must be greater than zero.", nameof(id));
        }
    }
}
