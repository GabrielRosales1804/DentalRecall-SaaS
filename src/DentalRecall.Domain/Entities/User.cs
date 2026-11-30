using DentalRecall.Domain.Common;

namespace DentalRecall.Domain.Entities;

public class User : BaseEntity, ITenantEntity
{
    /// <summary>
    /// Gets or sets the unique identifier for the tenant.
    /// </summary>
    public Guid TenantId { get; set; }
    /// <summary>
    /// Gets or sets the user's email address.
    /// </summary>
    public string Email { get; set; } = "";
    /// <summary>
    /// Gets or sets the hashed password.
    /// </summary>
    public string PasswordHash { get; set; } = "";
    /// <summary>
    /// Gets or sets the person's full name.
    /// </summary>
    public string FullName { get; set; } = "";
    /// <summary>
    /// Gets or sets the user's role.
    /// </summary>
    public string Role { get; set; } = "Admin"; // Admin, Recepcionista
}