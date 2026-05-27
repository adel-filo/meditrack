using Meditrack.Api.Data;
using Meditrack.Api.Dtos;
using Meditrack.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Meditrack.Api.Controllers;

[ApiController]
[Route("api/medications")]
public class MedicationsController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    public MedicationsController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<ActionResult<List<MedicationDto>>> GetMedications(
        [FromQuery] string? search,
        [FromQuery] string? form,
        [FromQuery] bool lowStockOnly = false)
    {
        var query = _dbContext.Medications.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var normalizedSearch = search.Trim().ToLower();

            query = query.Where(m =>
                m.Name.ToLower().Contains(normalizedSearch) ||
                m.AtcCode.ToLower().Contains(normalizedSearch));
        }

        if (!string.IsNullOrWhiteSpace(form))
        {
            var normalizedForm = form.Trim().ToLower();

            query = query.Where(m => m.Form.ToLower().Contains(normalizedForm));
        }

        if (lowStockOnly)
        {
            query = query.Where(m => m.CurrentStock < m.MinimumStock);
        }

        var medications = await query
            .OrderBy(m => m.Name)
            .Select(m => new MedicationDto
            {
                Id = m.Id,
                Name = m.Name,
                AtcCode = m.AtcCode,
                Form = m.Form,
                Strength = m.Strength,
                CurrentStock = m.CurrentStock,
                MinimumStock = m.MinimumStock,
                IsBelowMinimumStock = m.CurrentStock < m.MinimumStock
            })
            .ToListAsync();

        return Ok(medications);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MedicationDto>> GetMedication(Guid id)
    {
        var medication = await _dbContext.Medications
            .AsNoTracking()
            .Where(m => m.Id == id)
            .Select(m => new MedicationDto
            {
                Id = m.Id,
                Name = m.Name,
                AtcCode = m.AtcCode,
                Form = m.Form,
                Strength = m.Strength,
                CurrentStock = m.CurrentStock,
                MinimumStock = m.MinimumStock,
                IsBelowMinimumStock = m.CurrentStock < m.MinimumStock
            })
            .FirstOrDefaultAsync();

        if (medication is null)
        {
            return NotFound();
        }

        return Ok(medication);
    }

    [HttpPost]
    public async Task<ActionResult<MedicationDto>> CreateMedication(CreateMedicationRequest request)
    {
        var medication = new Medication
        {
            Name = request.Name.Trim(),
            AtcCode = request.AtcCode.Trim(),
            Form = request.Form.Trim(),
            Strength = request.Strength.Trim(),
            CurrentStock = request.CurrentStock,
            MinimumStock = request.MinimumStock
        };

        _dbContext.Medications.Add(medication);
        await _dbContext.SaveChangesAsync();

        var response = new MedicationDto
        {
            Id = medication.Id,
            Name = medication.Name,
            AtcCode = medication.AtcCode,
            Form = medication.Form,
            Strength = medication.Strength,
            CurrentStock = medication.CurrentStock,
            MinimumStock = medication.MinimumStock,
            IsBelowMinimumStock = medication.CurrentStock < medication.MinimumStock
        };

        return CreatedAtAction(nameof(GetMedication), new { id = medication.Id }, response);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<MedicationDto>> UpdateMedication(Guid id, UpdateMedicationRequest request)
    {
        var medication = await _dbContext.Medications.FirstOrDefaultAsync(m => m.Id == id);

        if (medication is null)
        {
            return NotFound();
        }

        medication.Name = request.Name.Trim();
        medication.AtcCode = request.AtcCode.Trim();
        medication.Form = request.Form.Trim();
        medication.Strength = request.Strength.Trim();
        medication.CurrentStock = request.CurrentStock;
        medication.MinimumStock = request.MinimumStock;
        medication.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync();

        return Ok(new MedicationDto
        {
            Id = medication.Id,
            Name = medication.Name,
            AtcCode = medication.AtcCode,
            Form = medication.Form,
            Strength = medication.Strength,
            CurrentStock = medication.CurrentStock,
            MinimumStock = medication.MinimumStock,
            IsBelowMinimumStock = medication.CurrentStock < medication.MinimumStock
        });
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteMedication(Guid id)
    {
        var medication = await _dbContext.Medications.FirstOrDefaultAsync(m => m.Id == id);

        if (medication is null)
        {
            return NotFound();
        }

        var isUsedInOrders = await _dbContext.OrderItems.AnyAsync(i => i.MedicationId == id);

        if (isUsedInOrders)
        {
            return Conflict("This medication is used in an order and cannot be deleted.");
        }

        _dbContext.Medications.Remove(medication);
        await _dbContext.SaveChangesAsync();

        return NoContent();
    }
}