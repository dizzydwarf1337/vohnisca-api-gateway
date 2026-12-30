namespace Application.Interfaces.RpcClients;

public interface IAuthRpcClient
{
    Task<RpcResult<LoginResult>> LoginAsync(string email, string password, string? address);
    Task<RpcResult<SignUpResult>> SignUpAsync(string email, string password, string passwordConfirmation, string name, string? locale, string? address);
    Task<RpcResult<ConfirmEmailResult>> ConfirmEmailAsync(string userMail, string token);
    Task<RpcResult<RefreshToken>> RefreshToken(string refreshToken);
    Task<RpcResult<FoundPeople>> FindPeople(string name, string token);
    Task<RpcResult<LoginResult>> ChangePassword(string currentPassword, string newPassword, string token);
    Task<RpcResult<bool>> ChangeEmail(string password, string newEmail, string? locale, string token);
    Task<RpcResult<bool>> DeleteAccount(string password, string token);
}

public record LoginResult(string AccessToken, string RefreshToken, string TokenType, int ExpiresIn, string? Message);
public record FoundPerson(Guid Id, string Name);
public record FoundPeople(List<FoundPerson> People);
public record SignUpResult(string? Message);
public record ConfirmEmailResult(string? Message);
public record RefreshToken(string AccessToken, string TokenType, int ExpiresIn, string Message);