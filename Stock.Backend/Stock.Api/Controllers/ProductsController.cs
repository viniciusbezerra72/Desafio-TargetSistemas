using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stock.Infrastructure;   
using Stock.Domain.Entities; 

namespace Stock.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;
    public ProductsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        var items = await _db.Products
            .AsNoTracking()
            .Select(p => new
            {
                
                ProductCode = p.ProductCode, 
                ProductDescription = p.ProductDescription,
                CurrentStock = p.CurrentStock,
                Units = p.Units.Select(u => new { u.Code, u.Factor }) 
            })
            .ToListAsync(ct);

        return Ok(items);
    }
}
