using FluentResults;

namespace Service.Auth.Common.Errors;

public class InvalidRefreshToken : IError
{
   public List<IError> Reasons => throw new NotImplementedException();

   public string Message => "Invalid refresh token.";

   public Dictionary<string, object> Metadata => throw new NotImplementedException();
}
