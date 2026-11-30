using DentalRecall.Domain.Common;

namespace DentalRecall.Domain.Entities;

public class Tenant : BaseEntity
{
    /// <summary>
    /// Gets or sets the name.
    /// </summary>
    public string Name { get; set; } = "";
    /// <summary>
    /// Name of Clinic
    /// </summary>
    public string Slug { get; set; } = "";
    /// <summary>
    /// Gets or sets the Stripe customer ID.
    /// </summary>
    public string? StripeCustomerId { get; set; }
    /// <summary>
    /// Confirmation of the tenant's active status. If true, the tenant is active; otherwise, it is inactive.
    /// </summary>
    public bool IsActive { get; set; } = true;
}