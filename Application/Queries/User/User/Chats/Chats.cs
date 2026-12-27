using Application.Core.ApiResponse;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.User.Chats;

public sealed record ChatPerson(Guid Id, string UserName, string ProfilePicturePath, bool IsOnline, DateTime? LastSeen);
public sealed record ChatMessage(Guid Id, Guid ChatId, Guid SenderId, string? Content, DateTime SentAt, bool IsDeleted, bool IsRead);
public sealed record ChatView(Guid Id, ChatPerson With, ChatMessage? LastMessage, int Unread, bool CanWrite);
public sealed record MessagePage(ChatMessage[] Messages, bool HasMore);

public sealed class GetChats : UserRequest<ChatView[]>;

public sealed class OpenChat : UserRequest<ChatView>
{
    // Not UserId: that is the one who asks.
    public required Guid WithUserId { get; init; }
}

public sealed class GetMessages : UserRequest<MessagePage>
{
    public required Guid ChatId { get; init; }
    public Guid? Before { get; init; }
    public int Take { get; init; } = 50;
}

public sealed class SendMessage : UserRequest<ChatMessage>
{
    // Made by the client: a message sent again after a lost answer is the same message.
    public required Guid Id { get; init; }
    public Guid ChatId { get; set; }
    public required string Content { get; init; }
}

public sealed class ReadChat : UserRequest<bool>
{
    public required Guid ChatId { get; init; }
}

public sealed class DeleteMessage : UserRequest<bool>
{
    public required Guid Id { get; init; }
}

public sealed class ChatHandlers(IUserRpcClient users) :
    IRequestHandler<GetChats, ApiResponse<ChatView[]>>,
    IRequestHandler<OpenChat, ApiResponse<ChatView>>,
    IRequestHandler<GetMessages, ApiResponse<MessagePage>>,
    IRequestHandler<SendMessage, ApiResponse<ChatMessage>>,
    IRequestHandler<ReadChat, ApiResponse<bool>>,
    IRequestHandler<DeleteMessage, ApiResponse<bool>>
{
    public async Task<ApiResponse<ChatView[]>> Handle(GetChats request, CancellationToken ct)
        => (await users.GetChats(request, request.Token!)).ToApiResponse(x => x);

    public async Task<ApiResponse<ChatView>> Handle(OpenChat request, CancellationToken ct)
        => (await users.OpenChat(request, request.Token!)).ToApiResponse(x => x);

    public async Task<ApiResponse<MessagePage>> Handle(GetMessages request, CancellationToken ct)
        => (await users.GetMessages(request, request.Token!)).ToApiResponse(x => x);

    public async Task<ApiResponse<ChatMessage>> Handle(SendMessage request, CancellationToken ct)
        => (await users.SendMessage(request, request.Token!)).ToApiResponse(x => x);

    public async Task<ApiResponse<bool>> Handle(ReadChat request, CancellationToken ct)
        => (await users.ReadChat(request, request.Token!)).ToApiResponse(x => x);

    public async Task<ApiResponse<bool>> Handle(DeleteMessage request, CancellationToken ct)
        => (await users.DeleteMessage(request, request.Token!)).ToApiResponse(x => x);
}
