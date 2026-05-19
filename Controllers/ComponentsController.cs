using Microsoft.AspNetCore.Mvc;
using Zad7_EF_Core.DTOs;
using Zad7_EF_Core.Services;

namespace Zad7_EF_Core.Controllers;

[ApiController]
[Route("api/[controller]")] 
public class PCsController : ControllerBase
{
    private readonly IPcService _pcService;

    public PCsController(IPcService pcService)
    {
        _pcService = pcService;
    }

    [HttpGet]
    public async Task<IActionResult> GetPcs()
    {
        var pcs = await _pcService.GetAllPcsAsync();
        return Ok(pcs); 
    }

    [HttpGet("{id}/components")]
    public async Task<IActionResult> GetPcComponents(int id)
    {
        var components = await _pcService.GetPcComponentsAsync(id);
        
        if (components == null)
            return NotFound($"Komputer o ID {id} nie został znaleziony."); 

        return Ok(components); 
    }

    [HttpPost]
    public async Task<IActionResult> AddPc([FromBody] PcRequestDto request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState); 

        var createdPc = await _pcService.AddPcAsync(request);
        
        return CreatedAtAction(nameof(GetPcs), new { id = createdPc.Id }, createdPc); 
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePc(int id, [FromBody] PcRequestDto request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState); 

        var updatedPc = await _pcService.UpdatePcAsync(id, request);

        if (updatedPc == null)
            return NotFound($"Komputer o ID {id} nie został znaleziony."); 

        return Ok(updatedPc); // 200 OK
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePc(int id)
    {
        var isDeleted = await _pcService.DeletePcAsync(id);

        if (!isDeleted)
            return NotFound($"Komputer o ID {id} nie został znaleziony."); 

        return NoContent(); 
    }
}