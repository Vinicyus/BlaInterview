using BlaInterview.Application.DTOs;

namespace BlaInterview.Application.Interfaces;

public interface IUserService
{
    Task<UserDto> RegisterAsync(RegisterRequestDto dto);
    Task<LoginResponseDto> LoginAsync(LoginRequestDto dto);
    Task<UserDto?> GetByIdAsync(Guid id);
}
