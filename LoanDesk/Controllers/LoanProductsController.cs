using AutoMapper;
using LoanDesk.Data;
using LoanDesk.DTOs.LoanOfficerDTOs;
using LoanDesk.DTOs.LoanProductDTOs;
using LoanDesk.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoanDesk.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LoanProductsController(DBcontext context, IMapper mapper) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<LoanProductResponseDto>>> GetAll()
    {
        var items = await context.LoanProducts.AsNoTracking().ToListAsync();
        return Ok(mapper.Map<IEnumerable<LoanProductResponseDto>>(items));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<LoanProductResponseDto>> GetById(int id)
    {
        var item = await context.LoanProducts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return item is null ? NotFound() : Ok(mapper.Map<LoanProductResponseDto>(item));
    }

    [HttpPost]
    public async Task<ActionResult<LoanProductResponseDto>> Create(CreateLoanProductDto dto)
    {
        var item = mapper.Map<LoanProduct>(dto);
        context.LoanProducts.Add(item);
        await context.SaveChangesAsync();

        var response = mapper.Map<LoanProductResponseDto>(item);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateLoanProductDto dto)
    {
        var item = await context.LoanProducts.FindAsync(id);
        if (item is null)
            return NotFound();

        mapper.Map(dto, item);
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await context.LoanProducts.FindAsync(id);
        if (item is null)
            return NotFound();

        context.LoanProducts.Remove(item);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
