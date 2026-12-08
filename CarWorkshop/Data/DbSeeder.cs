using CarWorkshop.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CarWorkshop.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

        await db.Database.MigrateAsync();

        foreach (var role in new[] { "Admin", "User" })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        await CreateUserAsync(userManager, "admin@alfaholicy.pl", "601 100 200", "Admin123!", "Admin");
        var client = await CreateUserAsync(userManager, "michal@test.pl", "601 234 567", "Michal123!", "User");

        if (!await db.TimeSlots.AnyAsync())
        {
            for (var day = 1; day <= 14; day++)
            {
                var date = DateTime.Today.AddDays(day);
                if (date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
                {
                    continue;
                }

                for (var hour = 8; hour <= 15; hour++)
                {
                    db.TimeSlots.Add(new TimeSlot { Start = date.AddHours(hour) });
                }
            }

            await db.SaveChangesAsync();
        }

        if (!await db.Reservations.AnyAsync())
        {
            var slots = await db.TimeSlots.OrderBy(t => t.Start).Take(12).ToListAsync();

            db.Reservations.AddRange(
                new Reservation { UserId = client.Id, ServiceId = 1, TimeSlotId = slots[1].Id, Car = "Skoda Octavia", PlateNumber = "PO 4821K", Status = ReservationStatus.Approved, CreatedAt = DateTime.Now.AddDays(-3) },
                new Reservation { UserId = client.Id, ServiceId = 4, TimeSlotId = slots[5].Id, Car = "Skoda Octavia", PlateNumber = "PO 4821K", Notes = "Piszczą hamulce przy zatrzymaniu.", CreatedAt = DateTime.Now.AddDays(-1) },
                new Reservation { UserId = client.Id, ServiceId = 2, TimeSlotId = slots[11].Id, Car = "Toyota Yaris", PlateNumber = "PZ 73HL2", CreatedAt = DateTime.Now });

            await db.SaveChangesAsync();
        }
    }

    private static async Task<IdentityUser> CreateUserAsync(UserManager<IdentityUser> userManager, string email, string phone, string password, string role)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user != null)
        {
            return user;
        }

        user = new IdentityUser { UserName = email, Email = email, PhoneNumber = phone, EmailConfirmed = true };
        await userManager.CreateAsync(user, password);
        await userManager.AddToRoleAsync(user, role);
        return user;
    }
}
