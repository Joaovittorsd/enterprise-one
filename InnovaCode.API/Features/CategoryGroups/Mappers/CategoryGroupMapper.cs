using InnovaCode.API.Features.CategoryGroups.Responses;
using InnovaCode.Domain;

namespace InnovaCode.API.Features.CategoryGroups.Mappers;

public static class CategoryMapper
{
    internal static ICollection<CategoryGroupResponse> EntityListToResponseList(IEnumerable<CategoryGroup> group)
    {
        return group.Select(EntityResponse).ToList();
    }

    internal static CategoryGroupResponse EntityResponse(CategoryGroup group)
    {
        return new CategoryGroupResponse(
            group.Id,
            group.Description,
            group.IsActive
        );
    }
}
