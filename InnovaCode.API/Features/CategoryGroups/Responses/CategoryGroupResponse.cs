namespace InnovaCode.API.Features.CategoryGroups.Responses;

public record CategoryGroupResponse(
    Guid Id,
    string Description,
    bool IsActive
);