using BlaInterview.Domain.Entities;

namespace BlaInterview.Application.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}
