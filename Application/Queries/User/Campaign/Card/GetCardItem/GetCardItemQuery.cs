using Application.Commands.User.Campaign.Card.SaveCardStatBlock;
using Application.Core.ApiResponse;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Campaign.Card.GetCardItem;

public class GetCardItemQuery : UserRequest<CardItem>
{
    public Guid CardId { get; init; }
}

// Item null: a draft, or (Simplified) an item the workshop doesn't show the caller: the card's own refData has what the campaign keeps of it.
public record CardItem(Guid CardId, Guid? ItemId, bool IsMine, ItemDetail? Item, long? Revision, int Cards, bool Simplified);

public class GetCardItemQueryHandler(ICampaignRpcClient campaign, IWorkshopRpcClient workshop) : IRequestHandler<GetCardItemQuery, ApiResponse<CardItem>>
{
    public async Task<ApiResponse<CardItem>> Handle(GetCardItemQuery request, CancellationToken cancellationToken)
    {
        var asked = await campaign.GetItemCardSource(request.CardId, null, request.Token!);
        if (!asked.IsSuccess) return ApiResponse<CardItem>.From(asked);
        var source = asked.Data!.Source;
        if (source.ItemId is not { } itemId) return ApiResponse<CardItem>.Success(new(request.CardId, null, false, null, null, 0, false));
        var view = await workshop.GetItemById(itemId, request.Token!);
        if (!view.IsSuccess && !view.Is("item.not-found")) return ApiResponse<CardItem>.From(view);
        return ApiResponse<CardItem>.Success(new(request.CardId, itemId, view.Data?.IsMine == true, view.Data, view.Data?.Revision ?? source.Revision, source.Cards, view.Data is null));
    }
}
