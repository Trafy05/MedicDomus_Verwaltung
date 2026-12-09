using MedicDomus_Verwaltung.Data;
using MedicDomus_Verwaltung.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MedicDomus_Verwaltung.Controller;

[ApiController]
[Route("api/[controller]")]
public class PatientController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetPatients()
    {
        var patients = await dbContext.Patients.ToListAsync();
        return Ok(patients);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetPatient(int id)
    {
        var patient = await dbContext.Patients.FirstOrDefaultAsync(p => p.Id == id);
        if (patient == null) return NotFound();
        return Ok(patient);
    }

    [HttpPost]
    public async Task<IActionResult> AddPatient(Patient patient)
    {
        dbContext.Patients.Add(patient);
        await dbContext.SaveChangesAsync();
        return Created();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutPatient(int id, Patient updatedPatient)
    {
        var patient = await dbContext.Patients.FirstOrDefaultAsync(p => p.Id == id);
        if (patient == null) return NotFound();
        patient.Hausnummer = updatedPatient.Hausnummer;
        patient.Name = updatedPatient.Name;
        patient.Vorname = updatedPatient.Vorname;
        patient.PLZ = updatedPatient.PLZ;
        patient.Ort = updatedPatient.Ort;
        await dbContext.SaveChangesAsync();
        return Ok(patient);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePatient(int id)
    {
        var patient = await dbContext.Patients.FirstOrDefaultAsync(p => p.Id == id);
        if (patient == null) return NotFound();
        dbContext.Patients.Remove(patient);
        await dbContext.SaveChangesAsync();
        return NoContent();
    }
}