using DentalRecall.Application.Features.Appointments;
using DentalRecall.Application.Interfaces;
using DentalRecall.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DentalRecall.WebAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AppointmentsController : ControllerBase
{
    private readonly IApplicationDbContext _context;
    private readonly ITenantService _tenantService;

    public AppointmentsController(IApplicationDbContext context, ITenantService tenantService)
    {
        _context = context;
        _tenantService = tenantService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateAppointment(CreateAppointmentRequest request)
    {
        var appointment = new Appointment
        {
            PatientId = request.PatientId,
            ScheduledAt = request.ScheduledAt,
            TenantId = _tenantService.GetTenantId()
        };

        _context.Appointments.Add(appointment);
        await _context.SaveChangesAsync();

        return Ok(appointment);
    }
}