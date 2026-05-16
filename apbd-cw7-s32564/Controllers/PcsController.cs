using apbd_cw7_s32564.DTOs;
using apbd_cw7_s32564.Exceptions;
using apbd_cw7_s32564.Services;
using Microsoft.AspNetCore.Mvc;

namespace apbd_cw7_s32564.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PcsController(IPcService pcService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await pcService.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id:int}/components")]
    public async Task<IActionResult> GetComponents(int id)
    {
        try
        {
            var result = await pcService.GetComponentsAsync(id);
            return Ok(result);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var result = await pcService.GetByIdAsync(id);
            return Ok(result);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreatePcDto dto)
    {
        var result = await pcService.CreateAsync(dto);
        return Created($"api/pcs/{result.Id}", result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CreatePcDto dto)
    {
        try
        {
            var result = await pcService.UpdateAsync(id, dto);
            return Ok(result);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await pcService.DeleteAsync(id);
            return NoContent();
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
}