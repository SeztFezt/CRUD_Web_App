using Microsoft.AspNetCore.Mvc;
using ParameterApi.Data;

namespace ParameterApi.Models;

[ApiController]
[Route("api/[controller]")]
public class ParametersController : ControllerBase
{
    private readonly AppDbContext _context;

    public ParametersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_context.Parameters.ToList());
    }

    [HttpPost]
    public IActionResult Create(Parameter p)
    {
        _context.Parameters.Add(p);
        _context.SaveChanges();
        return Ok(p);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(long id)
    {
        var param = _context.Parameters.Find(id);
        if (param == null)
            return NotFound();

        _context.Parameters.Remove(param);
        _context.SaveChanges();

        return Ok();
    }

    [HttpPut("{id}")]
    public IActionResult Put(long id, Parameter updated)
    {
        var param = _context.Parameters.Find(id);
        if (param == null)
            return NotFound();

        param.Code = updated.Code;
        param.Description = updated.Description;

        _context.SaveChanges();

        return Ok(param);
    }

}
