using Meditrack.Api.Data;
using Meditrack.Api.Dtos;
using Meditrack.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Meditrack.Api.Controllers;

[ApiController]
[Route("api/care-units")]
public class CareUnitsController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    public CareUnitsController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<ActionResult<List<CareUnitDto>>> GetCareUnits()
    {
        var careUnits = await _dbContext.CareUnits
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CareUnitDto
            {
                Id = c.Id,
                Name = c.Name,
                Location = c.Location
            })
            .ToListAsync();

        return Ok(careUnits);
    }

    [HttpPost]
    public async Task<ActionResult<CareUnitDto>> CreateCareUnit(CreateCareUnitRequest request)
    {
        var careUnit = new CareUnit
        {
            Name = request.Name.Trim(),
            Location = request.Location?.Trim()
        };

        _dbContext.CareUnits.Add(careUnit);
        await _dbContext.SaveChangesAsync();

        var response = new CareUnitDto
        {
            Id = careUnit.Id,
            Name = careUnit.Name,
            Location = careUnit.Location
        };

        return CreatedAtAction(nameof(GetCareUnits), new { id = careUnit.Id }, response);
    }
}