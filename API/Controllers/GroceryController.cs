using Application.IService;
using Domain.Household;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]/[action]")]
public class GroceryController : ControllerBase
{
    private readonly ILogger<GroceryController> _logger;
    private readonly IGroceryService _groceryService;

    public GroceryController(ILogger<GroceryController> logger, IGroceryService groceryService)
    {
        _logger = logger;
        _groceryService = groceryService;
    }

    [HttpGet]
    public Grocery? Get(string id, string householdId)
    {
        var user = HttpContext.User;
        if (user.Identity?.IsAuthenticated != true || user.Identity.Name == null) return null;
        return _groceryService.Get(id, user.Identity.Name);
    }

    [HttpGet]
    public Grocery[] GetAllByGroceryListId(string groceryListId)
    {
        var user = HttpContext.User;
        if (user.Identity?.IsAuthenticated != true || user.Identity.Name == null) return [];
        return  _groceryService.GetAllByGroceryListId(groceryListId, user.Identity.Name);
    }
    
    [HttpGet]
    public Grocery[] GetAllByHouseholdId(string householdId)
    {
        var user = HttpContext.User;
        if (user.Identity?.IsAuthenticated != true || user.Identity.Name == null) return [];
        return  _groceryService.GetAllByHouseholdId(householdId, user.Identity.Name);
    }

    [HttpPost]
    public IActionResult Create(Grocery grocery)
    {
        var user = HttpContext.User;
        if (user.Identity?.IsAuthenticated != true || user.Identity.Name == null) return Unauthorized();
        return StatusCode((int)_groceryService.Create(grocery, user.Identity.Name));
    }

    [HttpPut]
    public IActionResult Update(Grocery grocery)
    {
        var user = HttpContext.User;
        if (user.Identity?.IsAuthenticated != true || user.Identity.Name == null) return Unauthorized();
        return StatusCode((int)_groceryService.Update(grocery, user.Identity.Name));
    }

    [HttpDelete]
    public IActionResult Delete(string id)
    {
        var user = HttpContext.User;
        if (user.Identity?.IsAuthenticated != true || user.Identity.Name == null) return Unauthorized();
        return StatusCode((int)_groceryService.Delete(id, user.Identity.Name));
    }
}