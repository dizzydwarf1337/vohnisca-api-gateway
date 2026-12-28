using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Workshop.AddMapPicture;

public class AddMapPictureCommandHandler : IRequestHandler<AddMapPictureCommand, ApiResponse<string>>
{
    private readonly IWorkshopRpcClient _client;
    public AddMapPictureCommandHandler(IWorkshopRpcClient client) => _client = client;

    public async Task<ApiResponse<string>> Handle(AddMapPictureCommand request, CancellationToken cancellationToken)
        => (await _client.AddMapPicture(request, request.Token!)).ToApiResponse(x => x, "Error adding the map picture");
}
