using FluentResults;

namespace Service.Auth.Common.Errors;

public class DuplicationEmailError : IError
{
   public List<IError> Reasons => throw new NotImplementedException();

   public string Message => "This Email already exists.";

   public Dictionary<string, object> Metadata => throw new NotImplementedException();
}
