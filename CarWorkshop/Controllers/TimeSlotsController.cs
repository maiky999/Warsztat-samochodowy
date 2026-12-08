using CarWorkshop.Data;
using CarWorkshop.Models;
using CarWorkshop.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarWorkshop.Controllers;

[Authorize(Roles = "Admin")]
public class TimeSlotsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(DateTime? week)
    {
        var weekStart = StartOfWeek(week ?? DateTime.Today);
        var weekEnd = weekStart.AddDays(7);

        var slots = await db.TimeSlots
            .Include(t => t.Reservations).ThenInclude(r => r.Service)
            .Include(t => t.Reservations).ThenInclude(r => r.User)
            .Where(t => t.Start >= weekStart && t.Start < weekEnd)
            .OrderBy(t => t.Start)
            .ToListAsync();

        var days = Enumerable.Range(0, 7)
            .Select(i => weekStart.AddDays(i))
            .Where(d => d.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday) || slots.Any(s => s.Start.Date == d))
            .ToList();

        var firstHour = Math.Min(8, slots.Select(s => s.Start.Hour).DefaultIfEmpty(8).Min());
        var lastHour = Math.Max(15, slots.Select(s => s.Start.Hour).DefaultIfEmpty(15).Max());

        return View(new SlotWeekViewModel
        {
            WeekStart = weekStart,
            Days = days,
            Hours = Enumerable.Range(firstHour, lastHour - firstHour + 1).ToList(),
            Slots = slots
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddSlot(DateTime start)
    {
        if (start <= DateTime.Now)
        {
            TempData["Error"] = "Nie można dodać terminu w przeszłości.";
        }
        else if (await db.TimeSlots.AnyAsync(t => t.Start == start))
        {
            TempData["Error"] = "Taki termin już istnieje.";
        }
        else
        {
            db.TimeSlots.Add(new TimeSlot { Start = start });
            await db.SaveChangesAsync();
            TempData["Success"] = $"Dodano termin {start:dd.MM, HH:mm}.";
        }

        return RedirectToAction(nameof(Index), new { week = start.ToString("yyyy-MM-dd") });
    }

    public IActionResult Create()
    {
        return View(new SlotFormViewModel { Date = DateTime.Today.AddDays(1) });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SlotFormViewModel model)
    {
        if (model.Date < DateTime.Today)
        {
            ModelState.AddModelError(nameof(model.Date), "Nie można dodać terminu w przeszłości.");
        }

        if (model.FromHour > model.ToHour)
        {
            ModelState.AddModelError(nameof(model.ToHour), "Godzina końcowa nie może być wcześniejsza niż początkowa.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var date = model.Date!.Value.Date;
        var added = 0;

        for (var hour = model.FromHour; hour <= model.ToHour; hour++)
        {
            var start = date.AddHours(hour);
            if (start > DateTime.Now && !await db.TimeSlots.AnyAsync(t => t.Start == start))
            {
                db.TimeSlots.Add(new TimeSlot { Start = start });
                added++;
            }
        }

        await db.SaveChangesAsync();

        TempData["Success"] = added > 0 ? $"Dodano terminy: {added}." : "Te godziny już istnieją.";
        return RedirectToAction(nameof(Index), new { week = date.ToString("yyyy-MM-dd") });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var slot = await db.TimeSlots.Include(t => t.Reservations).FirstOrDefaultAsync(t => t.Id == id);
        if (slot == null)
        {
            return NotFound();
        }

        var week = slot.Start.ToString("yyyy-MM-dd");

        if (slot.Reservations.Any())
        {
            TempData["Error"] = "Nie można usunąć terminu, który ma rezerwacje.";
            return RedirectToAction(nameof(Index), new { week });
        }

        db.TimeSlots.Remove(slot);
        await db.SaveChangesAsync();

        TempData["Success"] = "Usunięto termin.";
        return RedirectToAction(nameof(Index), new { week });
    }

    private static DateTime StartOfWeek(DateTime date) => date.Date.AddDays(-(((int)date.DayOfWeek + 6) % 7));
}
