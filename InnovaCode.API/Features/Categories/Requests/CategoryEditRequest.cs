namespace InnovaCode.API.Features.Categories.Requests;

public record CategoryEditRequest(
    Guid Id,
    Guid CategoryGroupId,
    string Code,
    string Description,
    bool IsActive
) : CategoryRequest(
    CategoryGroupId,
    Code,
    Description
);