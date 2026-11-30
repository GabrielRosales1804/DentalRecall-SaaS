using System.Linq.Expressions;
using DentalRecall.Application.Interfaces;
using DentalRecall.Domain.Common;
using DentalRecall.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DentalRecall.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    private readonly ITenantService _tenantService;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        ITenantService tenantService) : base(options)
    {
        _tenantService = tenantService;
    }

    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<Patient> Patients { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Filtro Global Multi-Tenant Dinámico
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(ITenantEntity).IsAssignableFrom(entityType.ClrType))
            {
                var parameter = Expression.Parameter(entityType.ClrType, "e");

                // Expresión: e.TenantId == _tenantService.GetTenantId()
                var tenantIdProperty = Expression.Property(parameter, nameof(ITenantEntity.TenantId));
                var tenantServiceProperty = Expression.Property(Expression.Constant(this), nameof(TenantServiceInstance));
                var getTenantIdMethod = typeof(ITenantService).GetMethod(nameof(ITenantService.GetTenantId))!;
                var getTenantIdCall = Expression.Call(tenantServiceProperty, getTenantIdMethod);

                var filter = Expression.Lambda(Expression.Equal(tenantIdProperty, getTenantIdCall), parameter);

                modelBuilder.Entity(entityType.ClrType).HasQueryFilter(filter);
            }
        }
    }

    // Propiedad auxiliar para que la expresión de EF Core pueda acceder al servicio
    public ITenantService TenantServiceInstance => _tenantService;
}