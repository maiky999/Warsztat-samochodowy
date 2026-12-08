using CarWorkshop.Data;
using CarWorkshop.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CarWorkshop.Controllers;

[Authorize]
public class ReservationsController(AppDbContext db, UserManager<IdentityUser> userManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        var userId = userManager.GetUserId(User);
        var reservations = await db.Reservations
            .Include(r => r.Service)
            .Include(r => r.TimeSlot)
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.TimeSlot!.Start)
            .ToListAsync();

        return View(reservations);
    }

    public async Task<IActionResult> Create(int? serviceId)
    {
        await FillListsAsync(null);
        return View(new Reservation { ServiceId = serviceId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ServiceId,TimeSlotId,Car,PlateNumber,Notes")] Reservation reservation)
    {
        await ValidateSlotAsync(reservation.TimeSlotId, null);

        if (!ModelState.IsValid)
        {
            await FillListsAsync(null);
            return View(reservation);
        }

        reservation.UserId = userManager.GetUserId(User)!;
        reservation.PlateNumber = reservation.PlateNumber.ToUpper();
        reservation.Status = ReservationStatus.Pending;
        reservation.CreatedAt = DateTime.Now;

        db.Reservations.Add(reservation);
        await db.SaveChangesAsync();

        TempData["Success"] = "Rezerwacja została wysłana i czeka na potwierdzenie warsztatu.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var reservation = await FindOwnAsync(id);
        if (reservation == null)
        {
            return NotFound();
        }

        if (!reservation.CanBeChanged)
        {
            TempData["Error"] = "Tej rezerwacji nie można już zmienić.";
            return RedirectToAction(nameof(Index));
        }

        await FillListsAsync(id);
        return View(reservation);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("ServiceId,TimeSlotId,Car,PlateNumber,Notes")] Reservation form)
    {
        var reservation = await FindOwnAsync(id);
        if (reservation == null)
        {
            return NotFound();
        }

        if (!reservation.CanBeChanged)
        {
            TempData["Error"] = "Tej rezerwacji nie można już zmienić.";
            return RedirectToAction(nameof(Index));
        }

        await ValidateSlotAsync(form.TimeSlotId, id);

        if (!ModelState.IsValid)
        {
            form.Id = id;
            await FillListsAsync(id);
            return View(form);
        }

        reservation.ServiceId = form.ServiceId;
        reservation.TimeSlotId = form.TimeSlotId;
        reservation.Car = form.Car;
        reservation.PlateNumber = form.PlateNumber.ToUpper();
        reservation.Notes = form.Notes;
        reservation.Status = ReservationStatus.Pending;
        await db.SaveChangesAsync();

        TempData["Success"] = "Zapisano zmiany. Rezerwacja ponownie czeka na potwierdzenie.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var reservation = await FindOwnAsync(id);
        if (reservation == null)
        {
            return NotFound();
        }

        if (reservation.CanBeChanged)
        {
            reservation.Status = ReservationStatus.Cancelled;
            await db.SaveChangesAsync();
            TempData["Success"] = "Rezerwacja została anulowana.";
        }

        return RedirectToAction(nameof(Index));
    }

    private Task<Reservation?> FindOwnAsync(int id)
    {
        var userId = userManager.GetUserId(User);
        return db.Reservations
            .Include(r => r.TimeSlot)
            .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);
    }

    private async Task ValidateSlotAsync(int? slotId, int? reservationId)
    {
        if (slotId == null)
        {
            return;
        }

        var slot = await db.TimeSlots.FindAsync(slotId);
        var taken = await db.Reservations.AnyAsync(r =>
            r.TimeSlotId == slotId &&
            r.Id != reservationId &&
            (r.Status == ReservationStatus.Pending || r.Status == ReservationStatus.Approved));

        if (slot == null || slot.Start <= DateTime.Now || taken)
        {
            ModelState.AddModelError(nameof(Reservation.TimeSlotId), "Ten termin jest już zajęty. Wybierz inną godzinę.");
        }
    }

    private async Task FillListsAsync(int? reservationId)
    {
        var services = await db.Services.OrderBy(s => s.Name).ToListAsync();
        ViewBag.Services = new SelectList(
            services.Select(s => new { s.Id, Text = $"{s.Name} – {s.Price} zł" }), "Id", "Text");

        ViewBag.Slots = await db.TimeSlots
            .Where(t => t.Start > DateTime.Now && !t.Reservations.Any(r =>
                r.Id != reservationId &&
                (r.Status == ReservationStatus.Pending || r.Status == ReservationStatus.Approved)))
            .OrderBy(t => t.Start)
            .ToListAsync();
    }
}
