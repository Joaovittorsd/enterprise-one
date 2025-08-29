using System.ComponentModel.DataAnnotations;

namespace InnovaCode.API.Features.CategoryGroups.Requests;

public record CategoryGroupRequest(
    [Required] string Description
);