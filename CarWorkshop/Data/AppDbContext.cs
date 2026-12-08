using CarWorkshop.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CarWorkshop.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext(options)
{
    public DbSet<Service> Services => Set<Service>();
    public DbSet<TimeSlot> TimeSlots => Set<TimeSlot>();
    public DbSet<Reservation> Reservations => Set<Reservation>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<TimeSlot>().HasIndex(t => t.Start).IsUnique();

        builder.Entity<Reservation>()
            .HasOne(r => r.Service)
            .WithMany(s => s.Reservations)
            .HasForeignKey(r => r.ServiceId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Reservation>()
            .HasOne(r => r.TimeSlot)
            .WithMany(t => t.Reservations)
            .HasForeignKey(r => r.TimeSlotId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Reservation>()
            .HasOne(r => r.User)
            .WithMany()
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Service>().HasData(
            new Service { Id = 1, Name = "Wymiana oleju", Description = "Olej silnikowy i filtr oleju.", Price = 120, DurationMinutes = 45 },
            new Service { Id = 2, Name = "Przegląd okresowy", Description = "Kontrola hamulców, zawieszenia, płynów i oświetlenia.", Price = 250, DurationMinutes = 120 },
            new Service { Id = 3, Name = "Diagnostyka komputerowa", Description = "Odczyt i kasowanie błędów.", Price = 100, DurationMinutes = 30 },
            new Service { Id = 4, Name = "Wymiana klocków hamulcowych", Description = "Klocki na jednej osi.", Price = 160, DurationMinutes = 60 },
            new Service { Id = 5, Name = "Wymiana opon", Description = "Zmiana kompletu kół z wyważeniem.", Price = 140, DurationMinutes = 45 },
            new Service { Id = 6, Name = "Chiptuning Stage 1", Description = "Nowa mapa sterownika bez zmian w osprzęcie, pomiar na hamowni przed i po.", Price = 1200, DurationMinutes = 240 },
            new Service { Id = 7, Name = "Chiptuning Stage 2", Description = "Mapa pod sportowy wydech, dolot i intercooler, pomiar na hamowni.", Price = 2200, DurationMinutes = 360 },
            new Service { Id = 8, Name = "Pomiar mocy na hamowni", Description = "Wykres mocy i momentu obrotowego.", Price = 300, DurationMinutes = 60 },
            new Service { Id = 9, Name = "Wymiana rozrządu", Description = "Pasek z napinaczem, rolkami i pompą wody.", Price = 1400, DurationMinutes = 300 },
            new Service { Id = 10, Name = "Wymiana sprzęgła", Description = "Tarcza, docisk i łożysko oporowe.", Price = 1100, DurationMinutes = 360 },
            new Service { Id = 11, Name = "Serwis klimatyzacji", Description = "Odgrzybianie, uzupełnienie czynnika i kontrola szczelności.", Price = 200, DurationMinutes = 60 },
            new Service { Id = 12, Name = "Geometria kół", Description = "Ustawienie zbieżności i pochylenia kół.", Price = 150, DurationMinutes = 60 });
    }
}
