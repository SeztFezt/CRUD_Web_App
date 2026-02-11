using Microsoft.AspNetCore.Mvc;
using ParameterApi.Data;
using ParameterApi.Models;

[Route("api/[controller]")]
[ApiController]
public class AnalysesController : ControllerBase
{
    private readonly AppDbContext _context;

    public AnalysesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_context.Analyses.ToList());
    }

    [HttpPost]
    public IActionResult Post(Analysis analysis)
    {
        _context.Analyses.Add(analysis);
        _context.SaveChanges();
        return Ok(analysis);
    }

    [HttpPut("{id}")]
    public IActionResult Put(long id, Analysis analysis)
    {
        var existing = _context.Analyses.Find(id);

        if (existing == null)
            return NotFound();

        existing.Code = analysis.Code;
        existing.Description = analysis.Description;
        existing.ParameterId = analysis.ParameterId;
        existing.MethodId = analysis.MethodId;
        existing.SampleTypeId = analysis.SampleTypeId;
        existing.LeadTime = analysis.LeadTime;

        _context.SaveChanges();

        return Ok(existing);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(long id)
    {
        var existing = _context.Analyses.Find(id);

        if (existing == null)
            return NotFound();

        _context.Analyses.Remove(existing);
        _context.SaveChanges();

        return Ok();
    }
}
