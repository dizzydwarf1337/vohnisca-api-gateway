using Application.Core.ApiResponse;
using Application.Core.Mediatr.Requests.PublicRequest;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.Public.Campaign.PreviewInvitation;

// A command, not a query: the key goes in the body, an address is written into every journal on the way.
public class PreviewInvitationCommand : PublicRequest<InvitationPreview>
{
    public required string Key { get; init; }
}

public class PreviewInvitationCommandHandler(ICampaignRpcClient campaign) : IRequestHandler<PreviewInvitationCommand, ApiResponse<InvitationPreview>>
{
    public async Task<ApiResponse<InvitationPreview>> Handle(PreviewInvitationCommand request, CancellationToken cancellationToken)
        => (await campaign.PreviewInvitation(request.Key)).ToApiResponse(said => said.Invitation);
}
