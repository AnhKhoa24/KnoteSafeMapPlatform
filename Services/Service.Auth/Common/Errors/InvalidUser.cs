using FluentResults;

namespace Service.Auth.Common.Errors;

public class InvalidUser : IError
{
   public List<IError> Reasons => throw new NotImplementedException();

   public string Message => "Invalid account.";

   public Dictionary<string, object> Metadata => throw new NotImplementedException();
}
