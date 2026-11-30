using DentalRecall.Domain.Common;

namespace DentalRecall.Domain.Entities;

public class Patient : BaseEntity, ITenantEntity
{
    /// <summary>
    /// Gets or sets the unique identifier of the tenant.
    /// </summary>
    public Guid TenantId { get; set; }
    /// <summary>
    /// Gets or sets the patient's name.
    /// </summary>
    public string Name { get; set; } = "";
    /// <summary>
    /// Gets or sets the patient's phone number.
    /// </summary>
    public string Phone { get; set; } = "";
    /// <summary>
    /// Gets or sets the patient's email address.
    /// </summary>
    public string? Email { get; set; }
}