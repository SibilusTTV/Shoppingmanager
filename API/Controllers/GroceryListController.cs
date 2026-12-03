using Application.IService;
using Domain.ShoppingList;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]/[action]")]
public class GroceryListController : ControllerBase
{
    private readonly ILogger<GroceryListController> _logger;
    private readonly IGroceryListService _groceryListService;

    public GroceryListController(ILogger<GroceryListController> logger, IGroceryListService groceryListService)
    {
        _logger = logger;
        _groceryListService = groceryListService;
    }

    [HttpGet]
    public GroceryList? Get(string id)
    {
        var requester = HttpContext.User;
        if (requester.Identity?.IsAuthenticated != true) return null;
        
        return  _groceryListService.Get(id, requester.Identity?.Name ?? "");
    }

    [HttpPost]
    public IActionResult Create(string name, string householdId)
    {
        var requester = HttpContext.User;
        if (requester.Identity?.IsAuthenticated != true) return Unauthorized();

        return StatusCode((int)_groceryListService.Create(name, householdId, requester.Identity?.Name ?? ""));
    }

    [HttpPut]
    public IActionResult Update(GroceryList groceryList)
    {
        var requester = HttpContext.User;
        if (requester.Identity?.IsAuthenticated != true) return Unauthorized();
        
        return StatusCode((int)_groceryListService.Update(groceryList, requester.Identity?.Name ?? ""));
    }

    [HttpDelete]
    public IActionResult Delete(string id)
    {
        var requester = HttpContext.User;
        if (requester.Identity?.IsAuthenticated != true) return Unauthorized();
        
        return StatusCode((int)_groceryListService.Delete(id, requester.Identity?.Name ?? ""));
    }

    [HttpPatch]
    public IActionResult AddListItem(ListItem listItem)
    {
        var requester = HttpContext.User;
        if (requester.Identity?.IsAuthenticated != true) return Unauthorized();
        
        return StatusCode((int)_groceryListService.AddListItem(listItem, requester.Identity?.Name ?? ""));
    }

    [HttpPatch]
    public IActionResult UpdateListItem(ListItem listItem)
    {
        var requester = HttpContext.User;
        if (requester.Identity?.IsAuthenticated != true) return Unauthorized();
        
        return StatusCode((int)_groceryListService.UpdateListItem(listItem, requester.Identity?.Name ?? ""));
    }

    [HttpPatch]
    public IActionResult RemoveListItem(string id, string groceryListId)
    {
        var requester = HttpContext.User;
        if (requester.Identity?.IsAuthenticated != true) return Unauthorized();
        
        return StatusCode((int)_groceryListService.RemoveListItem(id, groceryListId, requester.Identity?.Name ?? ""));
    }
}