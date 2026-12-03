using Application.IService;
using Domain.Household;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]/[action]")]
public class ProductController : ControllerBase
{
    private readonly ILogger<ProductController> _logger;
    private readonly IProductService _productService;

    public ProductController(ILogger<ProductController> logger, IProductService productService)
    {
        _logger = logger;
        _productService = productService;
    }

    [HttpGet]
    public Product[] GetAll(string groceryListId, string groceryId)
    {
        var user = HttpContext.User;
        if (user.Identity?.IsAuthenticated != true) return [];
        
        return _productService.GetAllByGroceryListId(groceryListId, groceryId, user.Identity?.Name ?? "");
    }
}