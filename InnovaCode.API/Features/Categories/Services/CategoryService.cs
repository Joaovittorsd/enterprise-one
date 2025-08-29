using InnovaCode.API.Features.Categories.Mappers;
using InnovaCode.API.Features.Categories.Requests;
using InnovaCode.API.Features.Categories.Responses;
using InnovaCode.Core.Models;
using InnovaCode.Domain;

namespace InnovaCode.API.Features.Categories.Services;

public class CategoryService
{
    private readonly IRepositoryBase<Category> _repo;

    public CategoryService(IRepositoryBase<Category> repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<CategoryResponse>> GetCategoriesAsync(int skip, int take)
    {
        var response = await _repo.GetAsync(skip, take);
        return CategoryMapper.EntityListToResponseList(response);
    }

    public async Task<CategoryResponse?> GetCategoryByIdAsync(Guid id)
    {
        var category = await _repo.GetByIdAsync(id);
        if (category is null) return null;

        return CategoryMapper.EntityResponse(category);
    }

    public async Task<Category> CreateAsync(CategoryRequest request)
    {
        var category = new Category(
            Guid.NewGuid(),
            request.CategoryGroupId,
            request.Code,
            request.Description
        );
        await _repo.AddAsync(category);
        return category;
    }

    public async Task<CategoryResponse?> UpdateCategoryGroupAsync(CategoryEditRequest request)
    {
        var category = await _repo.GetByIdAsync(request.Id);
        if (category is null) return null;

        category.UpdateCategory(request.CategoryGroupId, request.Code, request.Description, request.IsActive);
        await _repo.UpdateAsync(category);

        return CategoryMapper.EntityResponse(category);
    }

    public async Task<bool> DeleteCategoryAsync(Guid id)
    {
        var category = await _repo.GetByIdAsync(id);
        if (category is null) return false;

        await _repo.DeleteAsync(category);
        return true;
    }
}
