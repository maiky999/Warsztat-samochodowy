using CarWorkshop.Data;
using CarWorkshop.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarWorkshop.Controllers;

public class ServicesController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var services = await db.Services.OrderBy(s => s.Name).ToListAsync();
        return View(services);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View(new Service { DurationMinutes = 60 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([Bind("Name,Description,Price,DurationMinutes")] Service service)
    {
        if (!ModelState.IsValid)
        {
            return View(service);
        }

        db.Services.Add(service);
        await db.SaveChangesAsync();

        TempData["Success"] = "Dodano usługę.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var service = await db.Services.FindAsync(id);
        return service == null ? NotFound() : View(service);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,Price,DurationMinutes")] Service service)
    {
        if (id != service.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(service);
        }

        db.Services.Update(service);
        await db.SaveChangesAsync();

        TempData["Success"] = "Zapisano zmiany.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var service = await db.Services.FindAsync(id);
        if (service == null)
        {
            return NotFound();
        }

        if (await db.Reservations.AnyAsync(r => r.ServiceId == id))
        {
            TempData["Error"] = "Nie można usunąć usługi, która ma rezerwacje.";
            return RedirectToAction(nameof(Index));
        }

        db.Services.Remove(service);
        await db.SaveChangesAsync();

        TempData["Success"] = "Usunięto usługę.";
        return RedirectToAction(nameof(Index));
    }
}
