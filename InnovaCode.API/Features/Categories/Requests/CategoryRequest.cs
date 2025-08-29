using System.ComponentModel.DataAnnotations;

namespace InnovaCode.API.Features.Categories.Requests;

public record CategoryRequest(
    [Required] Guid CategoryGroupId,
    [Required] string Code,
    [Required] string Description
);