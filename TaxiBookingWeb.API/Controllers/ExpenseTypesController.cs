using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaxiBookingWeb.Application.Common;
using TaxiBookingWeb.Application.DTOs;
using TaxiBookingWeb.Application.Interfaces;

namespace TaxiBookingWeb.API.Controllers;

[ApiController]
[Route("api/expense-types")]
[Authorize]
public class ExpenseTypesController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    public ExpenseTypesController(IUnitOfWork uow) => _uow = uow;

    [HttpGet]
    public ActionResult<ApiResponse<List<ExpenseTypeDto>>> GetAll()
    {
        var result = _uow.ExpenseTypes.Query()
            .Where(t => t.IsActive)
            .OrderBy(t => t.Name)
            .Select(t => new ExpenseTypeDto { Id = t.Id, Name = t.Name, IsActive = t.IsActive })
            .ToList();

        return Ok(ApiResponse<List<ExpenseTypeDto>>.Ok(result));
    }
}
