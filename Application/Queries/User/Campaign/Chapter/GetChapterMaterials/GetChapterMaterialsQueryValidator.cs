using FluentValidation;

namespace Application.Queries.User.Campaign.Chapter.GetChapterMaterials;

public class GetChapterMaterialsQueryValidator : AbstractValidator<GetChapterMaterialsQuery>
{
    public GetChapterMaterialsQueryValidator()
    {
        RuleFor(x => x.ChapterId).NotEmpty();
    }
}
