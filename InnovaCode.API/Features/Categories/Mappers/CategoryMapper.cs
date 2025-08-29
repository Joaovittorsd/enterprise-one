using InnovaCode.API.Features.Categories.Responses;
using InnovaCode.Domain;

namespace InnovaCode.API.Features.Categories.Mappers;

public static class CategoryMapper
{
    internal static ICollection<CategoryResponse> EntityListToResponseList(IEnumerable<Category> category)
    {
        return category.Select(EntityResponse).ToList();
    }

    internal static CategoryResponse EntityResponse(Category category)
    {
        return new CategoryResponse(
            category.Id,
            category.CategoryGroups!.Id,
            category.CategoryGroups.Description,
            category.Code,
            category.Description,
            category.IsActive
        );
    }
}
