using Application.Core.ApiResponse;
using Application.Interfaces.Behavior;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.Public.Auth.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, ApiResponse<LoginCommand.Result>>
{
    private readonly IAuthRpcClient _authGrpcClient;
    private readonly ICurrentUserService _currentUser;

    public LoginCommandHandler(IAuthRpcClient authGrpcClient, ICurrentUserService currentUser)
        => (_authGrpcClient, _currentUser) = (authGrpcClient, currentUser);

    public async Task<ApiResponse<LoginCommand.Result>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var result = await _authGrpcClient.LoginAsync(request.Email, request.Password, _currentUser.Address);
        return result.ToApiResponse(data => new LoginCommand.Result(
            data.AccessToken,
            data.RefreshToken,
            data.TokenType,
            data.ExpiresIn.ToString()
        ));
    }
}