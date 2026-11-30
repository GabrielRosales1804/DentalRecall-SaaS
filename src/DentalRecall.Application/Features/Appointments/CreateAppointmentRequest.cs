namespace DentalRecall.Application.Features.Appointments;

public class CreateAppointmentRequest
{
    public Guid PatientId { get; set; }
    public DateTime ScheduledAt { get; set; }
}