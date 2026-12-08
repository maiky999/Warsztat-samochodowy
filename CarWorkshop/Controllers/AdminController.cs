using CarWorkshop.Data;
using CarWorkshop.Models;
using CarWorkshop.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarWorkshop.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var now = DateTime.Now;
        var weekEnd = DateTime.Today.AddDays(8);

        var model = new DashboardViewModel
        {
            PendingCount = await db.Reservations.CountAsync(r => r.Status == ReservationStatus.Pending),
            UpcomingApprovedCount = await db.Reservations.CountAsync(r => r.Status == ReservationStatus.Approved && r.TimeSlot!.Start > now),
            FreeSlotsCount = await db.TimeSlots.CountAsync(t => t.Start > now && t.Start < weekEnd &&
                !t.Reservations.Any(r => r.Status == ReservationStatus.Pending || r.Status == ReservationStatus.Approved)),
            AllCount = await db.Reservations.CountAsync(),
            Pending = await db.Reservations
                .Include(r => r.Service)
                .Include(r => r.TimeSlot)
                .Include(r => r.User)
                .Where(r => r.Status == ReservationStatus.Pending)
                .OrderBy(r => r.TimeSlot!.Start)
                .ToListAsync(),
            TopServices = await db.Services
                .OrderByDescending(s => s.Reservations.Count(r => r.Status != ReservationStatus.Cancelled))
                .Take(5)
                .Select(s => new ServiceStat(s.Name, s.Reservations.Count(r => r.Status != ReservationStatus.Cancelled)))
                .ToListAsync()
        };

        return View(model);
    }

    public async Task<IActionResult> Reservations(ReservationStatus? status)
    {
        var query = db.Reservations
            .Include(r => r.Service)
            .Include(r => r.TimeSlot)
            .Include(r => r.User)
            .AsQueryable();

        if (status != null)
        {
            query = query.Where(r => r.Status == status);
        }

        ViewBag.Status = status;
        return View(await query.OrderByDescending(r => r.TimeSlot!.Start).ToListAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Approve(int id, string? returnUrl)
    {
        return ChangeStatusAsync(id, ReservationStatus.Approved, returnUrl);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Reject(int id, string? returnUrl)
    {
        return ChangeStatusAsync(id, ReservationStatus.Rejected, returnUrl);
    }

    private async Task<IActionResult> ChangeStatusAsync(int id, ReservationStatus status, string? returnUrl)
    {
        var reservation = await db.Reservations.FindAsync(id);
        if (reservation == null)
        {
            return NotFound();
        }

        if (reservation.Status == ReservationStatus.Pending)
        {
            reservation.Status = status;
            await db.SaveChangesAsync();
            TempData["Success"] = status == ReservationStatus.Approved ? "Rezerwacja zatwierdzona." : "Rezerwacja odrzucona.";
        }

        return Url.IsLocalUrl(returnUrl) ? Redirect(returnUrl) : RedirectToAction(nameof(Reservations));
    }
}
