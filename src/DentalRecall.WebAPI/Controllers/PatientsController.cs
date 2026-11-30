using DentalRecall.Application.Features.Patients;
using DentalRecall.Application.Interfaces;
using DentalRecall.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DentalRecall.WebAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PatientsController : ControllerBase
{
    private readonly IApplicationDbContext _context;
    private readonly ITenantService _tenantService; // <-- Inyectamos el servicio

    public PatientsController(IApplicationDbContext context, ITenantService tenantService)
    {
        _context = context;
        _tenantService = tenantService;
    }

    [HttpPost]
    public async Task<IActionResult> CreatePatient(CreatePatientRequest request)
    {
        // Obtenemos el TenantId real del token
        var tenantId = _tenantService.GetTenantId();

        var patient = new Patient
        {
            Name = request.Name,
            Phone = request.Phone,
            Email = request.Email,
            TenantId = tenantId // <-- LO ASIGNAMOS MANUALMENTE
        };

        _context.Patients.Add(patient);
        await _context.SaveChangesAsync();

        return Ok(patient);
    }

    [HttpGet]
    public async Task<IActionResult> GetPatients()
    {
        var patients = await _context.Patients.ToListAsync();
        return Ok(patients);
    }
}