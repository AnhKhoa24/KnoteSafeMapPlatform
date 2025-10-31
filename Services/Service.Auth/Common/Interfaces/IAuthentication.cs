using FluentResults;
using Service.Auth.Contracts;

namespace Service.Auth.Common.Interface;

public interface IAuthentication
{
   Task<Result<AuthenticationResult>> Register(RegisterService authenticationRequest);
   Task<Result<AuthenticationResult>> Login(LoginService request);
   Task<Result<RefreshTokenResult>> RefreshToken(RefreshTokenService request);
}
