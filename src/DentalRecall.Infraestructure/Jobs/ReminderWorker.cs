using DentalRecall.Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DentalRecall.Infrastructure.Jobs;

public class ReminderWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ReminderWorker> _logger;

    public ReminderWorker(IServiceScopeFactory scopeFactory, ILogger<ReminderWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("ReminderWorker iniciado. Escaneando citas...");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using (var scope = _scopeFactory.CreateScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();
                    var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

                    var tomorrow = DateTime.UtcNow.AddHours(24);

                    var appointmentsToRemind = await dbContext.Appointments
                        .IgnoreQueryFilters()
                        .Include(a => a.Patient)
                        .Where(a => a.ScheduledAt.Date == tomorrow.Date && a.ReminderSentAt == null)
                        .ToListAsync(stoppingToken);

                    foreach (var appointment in appointmentsToRemind)
                    {
                        if (appointment.Patient?.Email != null)
                        {
                            await emailService.SendReminderEmailAsync(
                                appointment.Patient.Email,
                                appointment.Patient.Name,
                                appointment.ScheduledAt);

                            appointment.ReminderSentAt = DateTime.UtcNow;
                        }
                    }

                    if (appointmentsToRemind.Any())
                    {
                        await dbContext.SaveChangesAsync(stoppingToken);
                    }
                }
            }
            catch (Exception ex)
            {
                // Si la base de datos no está lista, atrapamos el error y no apagamos la app
                _logger.LogError(ex, "Error en el Worker. Reintentando en 1 minuto...");
            }

            // Esperar 1 minuto antes de volver a escanear
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }
}