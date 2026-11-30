using DentalRecall.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DentalRecall.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Patient> Patients { get; }
    DbSet<Appointment> Appointments { get; }
    DbSet<Tenant> Tenants { get; }
    DbSet<User> Users { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}