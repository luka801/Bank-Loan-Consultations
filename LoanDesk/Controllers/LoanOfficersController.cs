using AutoMapper;
using LoanDesk.Data;
using LoanDesk.DTOs.LoanOfficerDTOs;
using LoanDesk.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoanDesk.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LoanOfficersController(DBcontext context, IMapper mapper) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<LoanOfficerResponseDto>>> GetAll()
    {
        var items = await context.LoanOfficers.AsNoTracking().ToListAsync();
        return Ok(mapper.Map<IEnumerable<LoanOfficerResponseDto>>(items));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<LoanOfficerResponseDto>> GetById(int id)
    {
        var item = await context.LoanOfficers.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return item is null ? NotFound() : Ok(mapper.Map<LoanOfficerResponseDto>(item));
    }

    [HttpPost]
    public async Task<ActionResult<LoanOfficerResponseDto>> Create(CreateLoanOfficerDto dto)
    {
        var item = mapper.Map<LoanOfficer>(dto);
        context.LoanOfficers.Add(item);
        await context.SaveChangesAsync();

        var response = mapper.Map<LoanOfficerResponseDto>(item);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateLoanOfficerDto dto)
    {
        var item = await context.LoanOfficers.FindAsync(id);
        if (item is null)
            return NotFound();

        mapper.Map(dto, item);
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await context.LoanOfficers.FindAsync(id);
        if (item is null)
            return NotFound();

        context.LoanOfficers.Remove(item);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
