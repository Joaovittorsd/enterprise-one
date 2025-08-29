using InnovaCode.API.Features.CategoryGroups.Mappers;
using InnovaCode.API.Features.CategoryGroups.Requests;
using InnovaCode.API.Features.CategoryGroups.Responses;
using InnovaCode.Core.Models;
using InnovaCode.Domain;

namespace InnovaCode.API.Features.CategoryGroups.Services;

public class CategoryGroupService
{
    private readonly IRepositoryBase<CategoryGroup> _repo;

    public CategoryGroupService(IRepositoryBase<CategoryGroup> repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<CategoryGroupResponse>> GetCategoryGroupsAsync(int skip, int take)
    {
        var response = await _repo.GetAsync(skip, take);
        return CategoryMapper.EntityListToResponseList(response);
    }

    public async Task<CategoryGroupResponse?> GetCategoryGroupByIdAsync(Guid id)
    {
        var group = await _repo.GetByIdAsync(id);
        if (group is null) return null;

        return CategoryMapper.EntityResponse(group);
    }

    public async Task<CategoryGroup> CreateAsync(CategoryGroupRequest request)
    {
        var group = new CategoryGroup(
            Guid.NewGuid(),
            request.Description
        );
        await _repo.AddAsync(group);
        return group;
    }

    public async Task<CategoryGroupResponse?> UpdateCategoryGroupAsync(CategoryGroupEditRequest request)
    {
        var group = await _repo.GetByIdAsync(request.Id);
        if (group is null) return null;

        group.UpdateCategoryGroup(request.Description, request.IsActive);
        await _repo.UpdateAsync(group);

        return CategoryMapper.EntityResponse(group);
    }

    public async Task<bool> DeleteCategoryGroupAsync(Guid id)
    {
        var group = await _repo.GetByIdAsync(id);
        if (group is null) return false;

        await _repo.DeleteAsync(group);
        return true;
    }
}
