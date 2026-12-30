using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.Public.Auth.SignUp;

public class SignUpCommandHandler : IRequestHandler<SignUpCommand, ApiResponse<SignUpCommand.Result>>
{
    private readonly IAuthRpcClient _authGrpcClient;

    public SignUpCommandHandler(IAuthRpcClient authGrpcClient)
        => _authGrpcClient = authGrpcClient;

    public async Task<ApiResponse<SignUpCommand.Result>> Handle(SignUpCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _authGrpcClient.SignUpAsync(request.Email, request.Password, request.PasswordConfirmation,
            request.Name, request.Locale);
        return result.ToApiResponse(_ => new SignUpCommand.Result(), "Enable to sign up");
    }
}