namespace DentalRecall.Application.Interfaces;

public interface IEmailService
{
    Task SendReminderEmailAsync(string toEmail, string patientName, DateTime appointmentDate);
}