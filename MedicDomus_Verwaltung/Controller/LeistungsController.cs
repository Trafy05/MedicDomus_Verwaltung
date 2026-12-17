using MedicDomus_Verwaltung.Data;
using MedicDomus_Verwaltung.Models;
using MedicDomus_Verwaltung.Models.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace MedicDomus_Verwaltung.Controller;

[ApiController]
[Route("api/[controller]")]
public class LeistungsController(Database database) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetLeistungen()
    {
        var result = await database.GetLeistungen();
        if (result.Success)
            return Ok(result.Object);
        return StatusCode(result.StatusCode, result.Message);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetLeistung(int id)
    {
        var result = await database.GetLeistung(id);
        if (result.Success)
            return Ok(result.Object);
        return StatusCode(result.StatusCode, result.Message);
    }
    
    [HttpPost]
    public async Task<IActionResult> AddLeistung(LeistungDto leistung)
    {
        var result = await database.PostLeistung(leistung);
        if (result.Success)
            return Created();
        return StatusCode(result.StatusCode, result.Message);
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> PutLeistung(int id, Leistung updatedLeistung)
    {
        var result = await database.GetLeistung(id);
        if (!result.Success) return StatusCode(result.StatusCode, result.Message);
        Leistung leistung = (Leistung)result.Object!;
        leistung.LeistungsNr = updatedLeistung.LeistungsNr;
        leistung.Bezeichnung = updatedLeistung.Bezeichnung;
        leistung.Abrechenbar = updatedLeistung.Abrechenbar;
        var update = await database.PutLeistung(leistung);
        if (update.Success)
            return Ok(update.Object);
        return StatusCode(update.StatusCode, update.Message);
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteLeistung(int id)
    {
        var result = await database.GetLeistung(id);
        if (!result.Success) return StatusCode(result.StatusCode, result.Message);
        var delete = await database.DeleteLeistung(id);
        if (delete.Success)
            return NoContent();
        return StatusCode(delete.StatusCode, delete.Message);
    }
}