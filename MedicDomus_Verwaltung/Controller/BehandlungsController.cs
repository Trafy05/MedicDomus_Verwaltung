using MedicDomus_Verwaltung.Data;
using MedicDomus_Verwaltung.Models;
using MedicDomus_Verwaltung.Models.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace MedicDomus_Verwaltung.Controller;

[ApiController]
[Route("api/[controller]")]
public class BehandlungsController(Database database) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetBehandlungen()
    {
        var result = await database.GetBehandlungen();
        if (result.Success)
            return Ok(result.Object);
        return StatusCode(result.StatusCode, result.Message);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetBehandlung(int id)
    {
        var result = await database.GetBehandlung(id);
        if (result.Success)
            return Ok(result.Object);
        return StatusCode(result.StatusCode, result.Message);
    }
    
    [HttpPost]
    public async Task<IActionResult> AddBehandlung(BehandlungDto behandlung)
    {
        var result = await database.PostBehandlung(behandlung);
        if (result.Success)
            return Created();
        return StatusCode(result.StatusCode, result.Message);
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> PutBehandlung(int id, Behandlung updatedBehandlung)
    {
        var result = await database.GetBehandlung(id);
        if (!result.Success) return StatusCode(result.StatusCode, result.Message);
        Behandlung behandlung = (Behandlung)result.Object!;
        behandlung.BehandlungsNr = updatedBehandlung.BehandlungsNr;
        behandlung.PatientenNr = updatedBehandlung.PatientenNr;
        behandlung.LeistungsNr = updatedBehandlung.LeistungsNr;
        behandlung.Datum = updatedBehandlung.Datum;
        behandlung.Preis = updatedBehandlung.Preis;
        var update = await database.PutBehandlung(behandlung);
        if (update.Success)
            return Ok(update.Object);
        return StatusCode(update.StatusCode, update.Message);
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBehandlung(int id)
    {
        var result = await database.GetBehandlung(id);
        if (!result.Success) return StatusCode(result.StatusCode, result.Message);
        var delete = await database.DeleteBehandlung(id);
        if (delete.Success)
            return NoContent();
        return StatusCode(delete.StatusCode, delete.Message);
    }
}