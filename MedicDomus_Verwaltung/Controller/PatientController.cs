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
    
    [HttpPut("{id}")]
    public async Task<IActionResult> PutPatient(int id, Patient updatedPatient)
    {
        var result = await database.GetPatient(id);
        if (!result.Success) return StatusCode(result.StatusCode, result.Message);
        Patient patient = (Patient)result.Object!;
        patient.HausNr = updatedPatient.HausNr;
        patient.Nachname = updatedPatient.Nachname;
        patient.Vorname = updatedPatient.Vorname;
        patient.Postleitzahl = updatedPatient.Postleitzahl;
        patient.Ort = updatedPatient.Ort;
        var update = await database.PutPatient(patient);
        if (update.Success)
            return Ok(update.Object);
        return StatusCode(update.StatusCode, update.Message);
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePatient(int id)
    {
        var result = await database.GetPatient(id);
        if (!result.Success) return StatusCode(result.StatusCode, result.Message);
        var patient = result.Object as Patient;
        var delete = await database.DeletePatient(id);
        if (delete.Success)
            return NoContent();
        return StatusCode(delete.StatusCode, delete.Message);
    }
}