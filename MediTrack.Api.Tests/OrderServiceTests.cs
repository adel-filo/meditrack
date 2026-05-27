using Meditrack.Api.Data;
using Meditrack.Api.Dtos;
using Meditrack.Api.Models;
using Meditrack.Api.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace MediTrack.Api.Tests;

[TestClass]
public class OrderServiceTests
{
    [TestMethod]
    public async Task UpdateStatusAsync_WhenOrderIsDelivered_IncreasesMedicationStock()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var dbContext = new AppDbContext(options);
        await dbContext.Database.EnsureCreatedAsync();

        var careUnitId = Guid.NewGuid();
        var medicationId = Guid.NewGuid();

        dbContext.CareUnits.Add(new CareUnit
        {
            Id = careUnitId,
            Name = "Test Care Unit",
            Location = "Stockholm"
        });

        dbContext.Medications.Add(new Medication
        {
            Id = medicationId,
            Name = "Test Medicine",
            AtcCode = "N02BE01",
            Form = "Tablett",
            Strength = "500 mg",
            CurrentStock = 5,
            MinimumStock = 2
        });

        await dbContext.SaveChangesAsync();

        var service = new OrderService(dbContext);

        var order = await service.CreateOrderAsync(new CreateOrderRequest
        {
            CareUnitId = careUnitId,
            Items = new List<CreateOrderItemRequest>
            {
                new()
                {
                    MedicationId = medicationId,
                    Quantity = 3
                }
            }
        });

        await service.UpdateStatusAsync(order.Id, new UpdateOrderStatusRequest
        {
            Status = OrderStatus.Sent
        });

        await service.UpdateStatusAsync(order.Id, new UpdateOrderStatusRequest
        {
            Status = OrderStatus.Confirmed
        });

        await service.UpdateStatusAsync(order.Id, new UpdateOrderStatusRequest
        {
            Status = OrderStatus.Delivered
        });

        var medication = await dbContext.Medications.FirstAsync(m => m.Id == medicationId);

        Assert.AreEqual(8, medication.CurrentStock);
    }
}