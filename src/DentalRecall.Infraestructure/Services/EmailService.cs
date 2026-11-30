using DentalRecall.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace DentalRecall.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;

    public EmailService(ILogger<EmailService> logger)
    {
        _logger = logger;
    }

    public Task SendReminderEmailAsync(string toEmail, string patientName, DateTime appointmentDate)
    {
        // En producción, aquí conectarías con SMTP o SendGrid.
        // Por ahora, simulamos el envío escribiéndolo en la consola.
        _logger.LogInformation("==================================================");
        _logger.LogInformation($"SIMULACIÓN DE CORREO ENVIADO A: {toEmail}");
        _logger.LogInformation($"Hola {patientName}, te recordamos tu cita el {appointmentDate:dd/MM/yyyy HH:mm}.");
        _logger.LogInformation("==================================================");

        return Task.CompletedTask;
    }
}