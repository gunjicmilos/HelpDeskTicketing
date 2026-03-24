using HelpDeskTicketing.Data.Repositories;
using HelpDeskTicketing.Models.DTOs;
using HelpDeskTicketing.Models.Entities;
using Microsoft.Extensions.Caching.Memory;

namespace HelpDeskTicketing.Services;

public class CategoryService : ICategoryService
{
    private readonly IRepository<Category> _categoryRepository;
    private readonly IMemoryCache _cache;
    private readonly ILogger<CategoryService> _logger;
    private const string CategoriesCacheKey = "all_categories";
    
    public CategoryService(
        IRepository<Category> categoryRepository,
        IMemoryCache cache,
        ILogger<CategoryService> logger)
    {
        _categoryRepository = categoryRepository;
        _cache = cache;
        _logger = logger;
    }
    
    public async Task<IEnumerable<CategoryResponseDto>> GetAllCategoriesAsync()
    {
        if (_cache.TryGetValue(CategoriesCacheKey, out IEnumerable<CategoryResponseDto>? cachedCategories) && cachedCategories != null)
        {
            _logger.LogInformation("Returning cached categories");
            return cachedCategories;
        }
        
        var categories = (await _categoryRepository.GetAllAsync()).ToList();
        
        var categoryDtos = categories.Select(c => new CategoryResponseDto
        {
            Id = c.Id,
            Name = c.Name
        }).ToList();
        
        var cacheOptions = new MemoryCacheEntryOptions()
            .SetAbsoluteExpiration(TimeSpan.FromHours(24));
            
        _cache.Set(CategoriesCacheKey, categoryDtos, cacheOptions);
        _logger.LogInformation("Cached {Count} categories", categoryDtos.Count);
        
        return categoryDtos;
    }
    
    public async Task<CategoryResponseDto?> GetCategoryByIdAsync(int id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        
        if (category == null)
            return null;
            
        return new CategoryResponseDto
        {
            Id = category.Id,
            Name = category.Name
        };
    }
    
    public async Task<CategoryResponseDto> CreateCategoryAsync(CreateCategoryDto categoryDto)
    {
        var category = new Category
        {
            Name = categoryDto.Name
        };
        
        var createdCategory = await _categoryRepository.AddAsync(category);
        
        _cache.Remove(CategoriesCacheKey);
        _logger.LogInformation("Category created and cache invalidated: {CategoryName}", category.Name);
        
        return new CategoryResponseDto
        {
            Id = createdCategory.Id,
            Name = createdCategory.Name
        };
    }
    
    public async Task<CategoryResponseDto?> UpdateCategoryAsync(int id, UpdateCategoryDto categoryDto)
    {
        var existingCategory = await _categoryRepository.GetByIdAsync(id);
        if (existingCategory == null)
            return null;
            
        existingCategory.Name = categoryDto.Name;
        
        await _categoryRepository.UpdateAsync(existingCategory);
        
        _cache.Remove(CategoriesCacheKey);
        _logger.LogInformation("Category updated and cache invalidated: {CategoryId}", id);
        
        return new CategoryResponseDto
        {
            Id = existingCategory.Id,
            Name = existingCategory.Name
        };
    }
    
    public async Task<bool> DeleteCategoryAsync(int id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category == null)
            return false;
            
        await _categoryRepository.DeleteAsync(category);
        
        _cache.Remove(CategoriesCacheKey);
        _logger.LogInformation("Category deleted and cache invalidated: {CategoryId}", id);
        
        return true;
    }
}
