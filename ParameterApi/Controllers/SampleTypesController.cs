using Microsoft.AspNetCore.Mvc;
using ParameterApi.Data;

namespace ParameterApi.Models;

[ApiController]
[Route("api/[controller]")]
public class SampleTypesController : ControllerBase
{
    private readonly AppDbContext _context;

    public SampleTypesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_context.SampleTypes.ToList());
    }

    [HttpPost]
    public IActionResult Post(SampleType s)
    {
        _context.SampleTypes.Add(s);
        _context.SaveChanges();
        return Ok(s);
    }

    [HttpPut("{id}")]
    public IActionResult Put(long id, SampleType sampleType)
    {
        var existing = _context.SampleTypes.Find(id);

        if (existing == null)
            return NotFound();

        existing.Code = sampleType.Code;
        existing.Description = sampleType.Description;

        _context.SaveChanges();

        return Ok(existing);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(long id)
    {
        var item = _context.SampleTypes.Find(id);
        if (item == null) return NotFound();

        _context.SampleTypes.Remove(item);
        _context.SaveChanges();
        return Ok();
    }
}
