using DentalRecall.Application.Interfaces;
using Microsoft.AspNetCore.Http;

namespace DentalRecall.Infrastructure.Services;

public class TenantService : ITenantService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public TenantService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid GetTenantId()
    {
        // Busca el claim "tenant_id" en el token del usuario logueado
        var tenantClaim = _httpContextAccessor.HttpContext?.User?.FindFirst("tenant_id")?.Value;

        if (string.IsNullOrEmpty(tenantClaim))
        {
            // Si no hay un tenant en el token, devolvemos un Guid vacío.
            // (Esto es útil para cuando el Worker escanea la base de datos en segundo plano).
            return Guid.Empty;
        }
        return Guid.Parse(tenantClaim);
    }
}