using Application.Core.ApiResponse;
using Application.Interfaces.Behavior;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.Public.Auth.SignUp;

public class SignUpCommandHandler : IRequestHandler<SignUpCommand, ApiResponse<SignUpCommand.Result>>
{
    private readonly IAuthRpcClient _authGrpcClient;
    private readonly ICurrentUserService _currentUser;

    public SignUpCommandHandler(IAuthRpcClient authGrpcClient, ICurrentUserService currentUser)
        => (_authGrpcClient, _currentUser) = (authGrpcClient, currentUser);

    public async Task<ApiResponse<SignUpCommand.Result>> Handle(SignUpCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _authGrpcClient.SignUpAsync(request.Email, request.Password, request.PasswordConfirmation,
            request.Name, request.Locale, _currentUser.Address);
        return result.ToApiResponse(_ => new SignUpCommand.Result(), "Enable to sign up");
    }
}