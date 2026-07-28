using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaxiBookingWeb.Application.Common;
using TaxiBookingWeb.Application.DTOs;
using TaxiBookingWeb.Application.Interfaces;

namespace TaxiBookingWeb.API.Controllers;

[ApiController]
[Route("api/expenses")]
[Authorize]
public class ExpensesController : ControllerBase
{
    private readonly IExpenseService _expenseService;
    private readonly ICurrentUserService _currentUser;
    private readonly IWebHostEnvironment _env;

    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".pdf" };
    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

    public ExpensesController(IExpenseService expenseService, ICurrentUserService currentUser, IWebHostEnvironment env)
    {
        _expenseService = expenseService;
        _currentUser = currentUser;
        _env = env;
    }

    private int? RestrictToUserId => _currentUser.IsAdmin ? null : _currentUser.UserId;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<ExpenseDto>>>> GetAll([FromQuery] ExpenseFilterDto filter)
    {
        var result = await _expenseService.GetAllAsync(filter, RestrictToUserId);
        return Ok(ApiResponse<PagedResult<ExpenseDto>>.Ok(result));
    }

    [HttpPost]
    [RequestSizeLimit(MaxFileSizeBytes)]
    public async Task<ActionResult<ApiResponse<ExpenseDto>>> Create([FromForm] ExpenseCreateDto dto, IFormFile? attachment)
    {
        var path = await SaveAttachmentAsync(attachment);
        var result = await _expenseService.CreateAsync(dto, _currentUser.UserId, path);
        return Ok(ApiResponse<ExpenseDto>.Ok(result, "Expense recorded."));
    }

    [HttpPut("{id:int}")]
    [RequestSizeLimit(MaxFileSizeBytes)]
    public async Task<ActionResult<ApiResponse<ExpenseDto>>> Update(int id, [FromForm] ExpenseCreateDto dto, IFormFile? attachment)
    {
        var path = await SaveAttachmentAsync(attachment);
        var result = await _expenseService.UpdateAsync(id, dto, path);
        return Ok(ApiResponse<ExpenseDto>.Ok(result, "Expense updated."));
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        await _expenseService.DeleteAsync(id);
        return Ok(ApiResponse<object>.Ok(new { }, "Expense deleted."));
    }

    private async Task<string?> SaveAttachmentAsync(IFormFile? file)
    {
        if (file == null || file.Length == 0) return null;

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext))
            throw new Application.Common.BadRequestException("Only jpg, jpeg, png, or pdf attachments are allowed.");

        var uploadsRoot = Path.Combine(_env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot"), "uploads", "expenses");
        Directory.CreateDirectory(uploadsRoot);

        var fileName = $"{Guid.NewGuid()}{ext}";
        var fullPath = Path.Combine(uploadsRoot, fileName);

        await using var stream = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"/uploads/expenses/{fileName}";
    }
}
