namespace Application.Interfaces.Behavior;

public interface ICurrentUserService
{
    Guid? UserId { get; }
    string? Token { get; }

    // The request's Idempotency-Key header, when the client sent one.
    string? IdempotencyKey { get; }

    // Where the request came from; null when only an address of our own network is seen, and that says nothing of the client.
    string? Address { get; }
}