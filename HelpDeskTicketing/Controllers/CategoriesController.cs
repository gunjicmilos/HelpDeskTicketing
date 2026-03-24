using HelpDeskTicketing.Models.DTOs;
using HelpDeskTicketing.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskTicketing.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;
    private readonly ILogger<CategoriesController> _logger;
    
    public CategoriesController(
        ICategoryService categoryService,
        ILogger<CategoriesController> logger)
    {
        _categoryService = categoryService;
        _logger = logger;
    }
    
    /// <summary>
    /// Get all categories (cached) - Available to all authenticated users
    /// </summary>
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAllCategories()
    {
        var categories = await _categoryService.GetAllCategoriesAsync();
        return Ok(categories);
    }
    
    /// <summary>
    /// Get category by ID - Available to all authenticated users
    /// </summary>
    [HttpGet("{id}")]
    [Authorize]
    public async Task<IActionResult> GetCategoryById(int id)
    {
        var category = await _categoryService.GetCategoryByIdAsync(id);
        
        if (category == null)
            return NotFound(new { message = "Category not found" });
            
        return Ok(category);
    }
    
    /// <summary>
    /// Create new category (Admin only)
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryDto createCategoryDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
            
        var createdCategory = await _categoryService.CreateCategoryAsync(createCategoryDto);
        
        return CreatedAtAction(nameof(GetCategoryById), new { id = createdCategory.Id }, createdCategory);
    }
    
    /// <summary>
    /// Update category (Admin only)
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateCategory(int id, [FromBody] UpdateCategoryDto updateCategoryDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
            
        var updatedCategory = await _categoryService.UpdateCategoryAsync(id, updateCategoryDto);
        
        if (updatedCategory == null)
            return NotFound(new { message = "Category not found" });
            
        return Ok(updatedCategory);
    }
    
    /// <summary>
    /// Delete category (Admin only)
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var result = await _categoryService.DeleteCategoryAsync(id);
        
        if (!result)
            return NotFound(new { message = "Category not found" });
            
        return NoContent();
    }
}
