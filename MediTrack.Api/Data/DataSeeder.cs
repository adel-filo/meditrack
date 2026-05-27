using Meditrack.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Meditrack.Api.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext dbContext)
    {
        if (!await dbContext.CareUnits.AnyAsync())
        {
            dbContext.CareUnits.AddRange(
                new CareUnit
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    Name = "Vårdcentral Solna",
                    Location = "Solna"
                },
                new CareUnit
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    Name = "Närakut Stockholm",
                    Location = "Stockholm"
                }
            );
        }

        if (!await dbContext.Medications.AnyAsync())
        {
            dbContext.Medications.AddRange(
                new Medication
                {
                    Name = "Paracetamol",
                    AtcCode = "N02BE01",
                    Form = "Tablett",
                    Strength = "500 mg",
                    CurrentStock = 40,
                    MinimumStock = 20
                },
                new Medication
                {
                    Name = "Ibuprofen",
                    AtcCode = "M01AE01",
                    Form = "Tablett",
                    Strength = "400 mg",
                    CurrentStock = 12,
                    MinimumStock = 15
                },
                new Medication
                {
                    Name = "Amoxicillin",
                    AtcCode = "J01CA04",
                    Form = "Kapsel",
                    Strength = "500 mg",
                    CurrentStock = 8,
                    MinimumStock = 10
                }
            );
        }

        await dbContext.SaveChangesAsync();
    }
}