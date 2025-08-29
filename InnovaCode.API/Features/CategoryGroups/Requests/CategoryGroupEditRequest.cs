namespace InnovaCode.API.Features.CategoryGroups.Requests;

public record CategoryGroupEditRequest(
    Guid Id,
    string Description,
    bool IsActive
) : CategoryGroupRequest(
    Description
);