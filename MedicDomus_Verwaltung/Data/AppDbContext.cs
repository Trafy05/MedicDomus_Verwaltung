using MedicDomus_Verwaltung.Models;
using Microsoft.EntityFrameworkCore;

namespace MedicDomus_Verwaltung.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Patient> Patienten => Set<Patient>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Patient>(entity =>
        {
            entity.ToTable("Patienten");
            entity.HasKey(patient => patient.Id);
            entity.Property(patient => patient.Straße).HasColumnName("Straße").IsRequired().HasMaxLength(150);
            entity.Property(patient => patient.Name).IsRequired().HasMaxLength(100);
            entity.Property(patient => patient.Vorname).IsRequired().HasMaxLength(100);
            entity.Property(patient => patient.Hausnummer).IsRequired().HasMaxLength(10);
            entity.Property(patient => patient.PLZ).IsRequired().HasMaxLength(10);
            entity.Property(patient => patient.Ort).IsRequired().HasMaxLength(100);
        });
    }
}
