using AutoMapper;
using LoanDesk.Data;
using LoanDesk.DTOs.ClientDTOs;
using LoanDesk.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoanDesk.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ClientsController(DBcontext context, IMapper mapper) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClientResponseDto>>> GetAll()
    {
        var items = await context.Clients.AsNoTracking().ToListAsync();
        return Ok(mapper.Map<IEnumerable<ClientResponseDto>>(items));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ClientResponseDto>> GetById(int id)
    {
        var item = await context.Clients.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return item is null ? NotFound() : Ok(mapper.Map<ClientResponseDto>(item));
    }

    [HttpPost]
    public async Task<ActionResult<ClientResponseDto>> Create(CreateClientDto dto)
    {
        var item = mapper.Map<Client>(dto);
        context.Clients.Add(item);
        await context.SaveChangesAsync();

        var response = mapper.Map<ClientResponseDto>(item);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateClientDto dto)
    {
        var item = await context.Clients.FindAsync(id);
        if (item is null)
            return NotFound();

        mapper.Map(dto, item);
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await context.Clients.FindAsync(id);
        if (item is null)
            return NotFound();

        context.Clients.Remove(item);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
