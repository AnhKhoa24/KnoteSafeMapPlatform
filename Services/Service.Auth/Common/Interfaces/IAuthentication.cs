using FluentResults;
using Service.Auth.Contracts;

namespace Service.Auth.Common.Interface;

public interface IAuthentication
{
   Task<Result<AuthenticationResult>> Register(RegisterRequest authenticationRequest);
   Task<Result<AuthenticationResult>> RefreshToken(string refreshToken);
   Task<Result<AuthenticationResult>> Login(LoginRequest request);
}
