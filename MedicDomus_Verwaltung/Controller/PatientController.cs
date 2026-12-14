using MedicDomus_Verwaltung.Data;
using MedicDomus_Verwaltung.Models;
using Microsoft.AspNetCore.Mvc;

namespace MedicDomus_Verwaltung.Controller;

[ApiController]
[Route("api/[controller]")]
public class PatientController(Database database) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetPatients()
    {
        var result = await database.GetPatients();
        if (result.Success)
            return Ok(result.Object);
        return StatusCode(result.StatusCode, result.Message);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetPatient(int id)
    {
        var result = await database.GetPatient(id);
        if (result.Success)
            return Ok(result.Object);
        return StatusCode(result.StatusCode, result.Message);
    }
    
    [HttpPost]
    public async Task<IActionResult> AddPatient(Patient patient)
    {
        var result = await database.PostPatient(patient);
        if (result.Success)
            return Created();
        return StatusCode(result.StatusCode, result.Message);
    }
    
    // [HttpPut("{id}")]
    // public async Task<IActionResult> PutPatient(int id, Patient updatedPatient)
    // {
    //     var patient = await database.Patients.FirstOrDefaultAsync(p => p.Id == id);
    //     if (patient == null) return NotFound();
    //     patient.Hausnummer = updatedPatient.Hausnummer;
    //     patient.Name = updatedPatient.Name;
    //     patient.Vorname = updatedPatient.Vorname;
    //     patient.PLZ = updatedPatient.PLZ;
    //     patient.Ort = updatedPatient.Ort;
    //     await database.SaveChangesAsync();
    //     return Ok(patient);
    // }
    //
    // [HttpDelete("{id}")]
    // public async Task<IActionResult> DeletePatient(int id)
    // {
    //     var patient = await database.Patients.FirstOrDefaultAsync(p => p.Id == id);
    //     if (patient == null) return NotFound();
    //     database.Patients.Remove(patient);
    //     await database.SaveChangesAsync();
    //     return NoContent();
    // }
}