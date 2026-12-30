using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.RpcClients;

public class AuthRpcClient : LaravelRpcClient, IAuthRpcClient
{
    public AuthRpcClient(IConfiguration configuration)
        : base(configuration["RpcServices:AuthService"] ?? throw new Exception("AuthService URI not set")) { }

    public async Task<RpcResult<LoginResult>> LoginAsync(string email, string password, string? address)
    {
        return Mapped(await SendRpcRequest<LoginResult>(
            "Login",
            new Dictionary<string, object>
            {
                { "email", email },
                { "password", password },
                { "clientIp", address! }
            },
            token: null,
            route: null,
            getErrorMessage: r => string.IsNullOrWhiteSpace(r.Message) ? null : r.Message
        ));
    }

    public async Task<RpcResult<SignUpResult>> SignUpAsync(string email, string password, string passwordConfirmation, string name, string? locale, string? address)
    {
        return Mapped(await SendRpcRequest<SignUpResult>(
            "SignUp",
            new Dictionary<string, object>
            {
                { "email", email },
                { "password", password },
                { "passwordConfirmation", passwordConfirmation },
                { "name", name },
                { "locale", locale! },
                { "clientIp", address! }
            },
            token: null,
            route: null,
            getErrorMessage: r => string.IsNullOrWhiteSpace(r.Message) ? null : r.Message
        ));
    }

    public async Task<RpcResult<ConfirmEmailResult>> ConfirmEmailAsync(string userMail, string token)
    {
        return Mapped(await SendRpcRequest<ConfirmEmailResult>(
            "ConfirmMail",
            new Dictionary<string, object>
            {
                { "userMail", userMail },
                { "token", token }
            },
            token: null,
            route: null,
            getErrorMessage: r => string.IsNullOrWhiteSpace(r.Message) ? null : r.Message
        ));
    }

    public async Task<RpcResult<RefreshToken>> RefreshToken(string refreshToken)
    {
        return Mapped(await SendRpcRequest<RefreshToken>(
            "Refresh",
            new Dictionary<string, object>
            {
                { "refreshToken", refreshToken }
            },
            token: null,
            route: null,
            getErrorMessage: r => string.IsNullOrWhiteSpace(r.Message) ? null : r.Message
        ));
    }

    public async Task<RpcResult<FoundPeople>> FindPeople(string name, string token)
    {
        var result = await SendRpcRequest<FoundPeople>("FindPeople", new Dictionary<string, object> { { "name", name } }, token: token);
        return result.IsSuccess ? result : RpcResult<FoundPeople>.Failure(result.Error, result.StatusCode switch { -32007 => 401, -32008 => 429, -32602 => 422, _ => 500 });
    }

    public Task<RpcResult<LoginResult>> ChangePassword(string currentPassword, string newPassword, string token)
        => Account<LoginResult>("ChangePassword", new() { { "currentPassword", currentPassword }, { "newPassword", newPassword } }, token);

    public async Task<RpcResult<bool>> ChangeEmail(string password, string newEmail, string? locale, string token)
        => Done(await Account<ConfirmEmailResult>("ChangeEmail", new() { { "password", password }, { "newEmail", newEmail }, { "locale", locale! } }, token));

    public async Task<RpcResult<bool>> DeleteAccount(string password, string token)
        => Done(await Account<ConfirmEmailResult>("DeleteAccount", new() { { "password", password } }, token));

    private static RpcResult<bool> Done(RpcResult<ConfirmEmailResult> result)
        => result.IsSuccess ? RpcResult<bool>.Success(true) : RpcResult<bool>.Failure(result.Error, result.StatusCode);

    private async Task<RpcResult<T>> Account<T>(string method, Dictionary<string, object> parameters, string token)
    {
        return Mapped(await SendRpcRequest<T>(method, parameters, token));
    }

    private static RpcResult<T> Mapped<T>(RpcResult<T> result)
    {
        if (!result.IsSuccess) result.StatusCode = result.Error?.Code == Errors.Unexpected.Code ? 502 : ToHttpStatus(result.StatusCode);
        return result;
    }

    // The auth service's own codes (its AGENTS.md). 401 is only for a stale access token: the client renews it and asks again.
    // A refused renewal must differ from one that couldn't be asked for (502): only the refused one signs the client out.
    private static int ToHttpStatus(int code) => code switch
    {
        -32002 or -32006 => 403,
        -32007 => 401,
        -32009 => 429,
        -32602 => 422,
        -32000 or -32001 or -32003 or -32004 or -32005 => 400,
        _ => 502
    };
}
