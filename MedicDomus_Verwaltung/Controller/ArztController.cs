using MedicDomus_Verwaltung.Data;
using MedicDomus_Verwaltung.Models;
using MedicDomus_Verwaltung.Models.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace MedicDomus_Verwaltung.Controller;

[ApiController]
[Route("api/[controller]")]
public class ArztController(Database database) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAerzte()
    {
        var result = await database.GetAerzte();
        if (result.Success)
            return Ok(result.Object);
        return StatusCode(result.StatusCode, result.Message);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetArzt(int id)
    {
        var result = await database.GetArzt(id);
        if (result.Success)
            return Ok(result.Object);
        return StatusCode(result.StatusCode, result.Message);
    }
    
    [HttpPost]
    public async Task<IActionResult> AddArzt(ArztDto arzt)
    {
        var result = await database.PostArzt(arzt);
        if (result.Success)
            return Created();
        return StatusCode(result.StatusCode, result.Message);
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> PutArzt(int id, Arzt updatedArzt)
    {
        var result = await database.GetArzt(id);
        if (!result.Success) return StatusCode(result.StatusCode, result.Message);
        Arzt arzt = (Arzt)result.Object!;
        arzt.ArztNr = updatedArzt.ArztNr;
        arzt.ArztName = updatedArzt.ArztName;
        arzt.ArztFaktor = updatedArzt.ArztFaktor;
        var update = await database.PutArzt(arzt);
        if (update.Success)
            return Ok(update.Object);
        return StatusCode(update.StatusCode, update.Message);
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteArzt(int id)
    {
        var result = await database.GetArzt(id);
        if (!result.Success) return StatusCode(result.StatusCode, result.Message);
        var delete = await database.DeleteArzt(id);
        if (delete.Success)
            return NoContent();
        return StatusCode(delete.StatusCode, delete.Message);
    }
}