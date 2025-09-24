using Blog.Core.Interfaces;
using Blog.Core.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Exchange.WebServices.Data;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var categories = await _categoryService.GetAllAsync();

            if (categories == null || !categories.Any())
            {
                return NotFound(new
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Message = "No Categories Found",
                    Data = new List<Category>()
                });
            }

            return Ok(new
            {
                StatusCode = StatusCodes.Status200OK,
                Message = "Categories Retrieved Successfully",
                Data = categories
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {

                StatusCode = StatusCodes.Status500InternalServerError,
                Message = "an error occured",

                error = ex.Message
            });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);

            if (category == null)
            {
                return NotFound(new
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Message = $"Category with ID {id} not found",
                    Data = (Category?)null
                });
            }

            return Ok(new
            {
                StatusCode = StatusCodes.Status200OK,
                Message = "Category Retrieved Successfully",
                Data = category
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                StatusCode = StatusCodes.Status400BadRequest,
                Message = ex.Message
            });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Category category)
    {
        try
        {
            await _categoryService.AddCategoryAsync(category);
            return Ok(new
            {
                StatusCode = StatusCodes.Status201Created,
                Message = "Category Created Successfully",
                Data = category
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                StatusCode = StatusCodes.Status400BadRequest,
                Message = ex.Message
            });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Category category)
    {
        try
        {
            if (id != category.Id)
            {
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = "Category ID mismatch"
                });
            }

            await _categoryService.UpdateCategoryAsync(category);

            return Ok(new
            {
                StatusCode = StatusCodes.Status200OK,
                Message = "Category Updated Successfully",
                Data = category
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                StatusCode = StatusCodes.Status400BadRequest,
                Message = ex.Message
            });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _categoryService.DeleteCategoryAsync(id);
            return Ok(new
            {
                StatusCode = StatusCodes.Status200OK,
                Message = "Category Deleted Successfully"
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                StatusCode = StatusCodes.Status400BadRequest,
                Message = ex.Message
            });
        }
    }
}
