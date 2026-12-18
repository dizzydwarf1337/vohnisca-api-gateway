using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Permission.SetMemberPermissions;

public class SetMemberPermissionsCommandHandler : IRequestHandler<SetMemberPermissionsCommand, ApiResponse<JsonElement?>>
{
    private readonly ICampaignRpcClient _campaign;

    public SetMemberPermissionsCommandHandler(ICampaignRpcClient campaign) { _campaign = campaign; }

    public async Task<ApiResponse<JsonElement?>> Handle(SetMemberPermissionsCommand request, CancellationToken cancellationToken)
    {
        var call = new PlanCall(request.CampaignId)
            .With("targetUserId", request.TargetUserId)
            .With("permissions", request.Permissions)
            .With("template", request.Template)
            .With("expectedVersion", request.ExpectedVersion);
        return (await _campaign.SetMemberPermissions(call, request.Token!)).ToApiResponse(r => (JsonElement?)r.GetProperty("coMaster"), "Error in SetMemberPermissions");
    }
}
