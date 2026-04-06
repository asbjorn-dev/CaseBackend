using System;
using InfinityElectronics.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;


namespace InfinityElectronics.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;
    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    // GET /api/products?search=laptop&categoryId=1&page=1&pageSize=10
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] int? categoryId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _productService.GetAllAsync(search, categoryId, page, pageSize);
        return Ok(result);
    }

    // GET /api/products/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _productService.GetByIdAsync(id);

        if (product is null)
            return NotFound($"Produkt med id {id} blev ikke fundet.");

        return Ok(product);
    }

    // GET /api/products/admin_only. Kun for at demonstrere [Authorize]
    [Authorize(Roles = "Admin")]
    [HttpGet("admin_only")]
    public IActionResult AdminOnly()
    {
        return Ok("Logged in as admin");
    }
}
