namespace DentalRecall.Application.Features.Patients;

public class CreatePatientRequest
{
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public string? Email { get; set; }
}