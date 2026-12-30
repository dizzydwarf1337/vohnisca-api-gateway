using Application.Core.ApiResponse;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using FluentValidation;
using MediatR;

namespace Application.Commands.User.User.Account;

// What the auth service keeps: each asks for the password again.
public sealed class ChangePassword : UserRequest<LoginResult>
{
    public required string CurrentPassword { get; init; }
    public required string NewPassword { get; init; }
}

public sealed class ChangePasswordValidator : AbstractValidator<ChangePassword>
{
    public ChangePasswordValidator()
    {
        RuleFor(x => x.CurrentPassword).NotEmpty();
        RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(6);
    }
}

// The new address takes effect once its confirmation link is opened.
public sealed class ChangeEmail : UserRequest<bool>
{
    public required string Password { get; init; }
    public required string NewEmail { get; init; }
    // The language of the letter.
    public string? Locale { get; set; }
}

public sealed class ChangeEmailValidator : AbstractValidator<ChangeEmail>
{
    public ChangeEmailValidator()
    {
        RuleFor(x => x.Password).NotEmpty();
        RuleFor(x => x.NewEmail).NotEmpty().EmailAddress();
    }
}

public sealed class DeleteAccount : UserRequest<bool>
{
    public required string Password { get; init; }
}

public sealed class DeleteAccountValidator : AbstractValidator<DeleteAccount>
{
    public DeleteAccountValidator() => RuleFor(x => x.Password).NotEmpty();
}

public sealed class AccountHandlers(IAuthRpcClient auth) :
    IRequestHandler<ChangePassword, ApiResponse<LoginResult>>,
    IRequestHandler<ChangeEmail, ApiResponse<bool>>,
    IRequestHandler<DeleteAccount, ApiResponse<bool>>
{
    public async Task<ApiResponse<LoginResult>> Handle(ChangePassword request, CancellationToken ct)
        => (await auth.ChangePassword(request.CurrentPassword, request.NewPassword, request.Token!)).ToApiResponse(x => x);

    public async Task<ApiResponse<bool>> Handle(ChangeEmail request, CancellationToken ct)
        => (await auth.ChangeEmail(request.Password, request.NewEmail, request.Locale, request.Token!)).ToApiResponse(x => x);

    public async Task<ApiResponse<bool>> Handle(DeleteAccount request, CancellationToken ct)
        => (await auth.DeleteAccount(request.Password, request.Token!)).ToApiResponse(x => x);
}
