using Microsoft.AspNetCore.Mvc;
using ParameterApi.Data;

[ApiController]
[Route("api/[controller]")]
public class MethodsController : ControllerBase
{
    private readonly AppDbContext _context;

    public MethodsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_context.Methods.ToList());
    }

    [HttpPost]
    public IActionResult Post(Method m)
    {
        _context.Methods.Add(m);
        _context.SaveChanges();
        return Ok(m);
    }

    [HttpPut("{id}")]
    public IActionResult Put(long id, Method method)
    {
        var existing = _context.Methods.Find(id);

        if (existing == null)
            return NotFound();

        existing.Code = method.Code;
        existing.Description = method.Description;

        _context.SaveChanges();

        return Ok(existing);
    }


    [HttpDelete("{id}")]
    public IActionResult Delete(long id)
    {
        var item = _context.Methods.Find(id);
        if (item == null) return NotFound();

        _context.Methods.Remove(item);
        _context.SaveChanges();
        return Ok();
    }
}
