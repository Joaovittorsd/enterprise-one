namespace InnovaCode.API.Features.Categories.Responses;

public record CategoryResponse(
    Guid Id,
    Guid CategoruGroupId,
    string CategoryGroupDescription,
    string Code,
    string Description,
    bool IsActive
);