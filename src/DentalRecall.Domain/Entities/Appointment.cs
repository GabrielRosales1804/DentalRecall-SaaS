using DentalRecall.Domain.Common;

namespace DentalRecall.Domain.Entities;

public class Appointment : BaseEntity, ITenantEntity
{
    /// <summary>
    /// Gets or sets the identifier of the tenant.
    /// </summary>
    public Guid TenantId { get; set; }
    /// <summary>
    /// Gets or sets the identifier of the patient.
    /// </summary>
    public Guid PatientId { get; set; }
    /// <summary>
    /// Gets or sets the patient.
    /// </summary>
    public Patient? Patient { get; set; }
    /// <summary>
    /// Gets or sets the date and time when the appointment is scheduled.
    /// </summary>
    public DateTime ScheduledAt { get; set; }
    /// <summary>
    /// Gets or sets the status of the appointment.
    /// </summary>
    public string Status { get; set; } = "Pending"; // Pending, Confirmed, NoShow, Completed
    /// <summary>
    /// Gets or sets the date and time when the reminder was sent.
    /// </summary>
    public DateTime? ReminderSentAt { get; set; }
}