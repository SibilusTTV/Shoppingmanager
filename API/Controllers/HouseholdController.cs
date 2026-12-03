
using Application.IService;
using Domain.Household;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]/[action]")]
public class HouseholdController : ControllerBase
{
    private readonly ILogger<HouseholdController> _logger;
    private readonly IHouseholdService _householdService;

    public HouseholdController(ILogger<HouseholdController> logger, IHouseholdService householdService)
    {
        _logger = logger;
        _householdService = householdService;
    }

    [HttpGet]
    public Household? Get(string id)
    {
        var requester = HttpContext.User;
        if (requester.Identity?.IsAuthenticated != true || requester.Identity.Name == null) return null;
        
        return _householdService.Get(id, requester.Identity.Name);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public Household[] GetAll()
    {
        return _householdService.GetAll();
    }

    [HttpGet]
    public Household[] GetHouseholdsForUser()
    {
        var requester = HttpContext.User;
        if (requester.Identity?.IsAuthenticated != true || requester.Identity.Name == null) return [];
        
        return _householdService.GetHouseholdsForUser(requester.Identity.Name);
    }

    [HttpPatch]
    public IActionResult AddToHousehold(string householdId, string userId, HouseholdRole role)
    {
        var requester = HttpContext.User;
        if (requester.Identity?.IsAuthenticated != true || requester.Identity.Name == null) return Unauthorized();
        
        var isAdmin = requester.IsInRole("Admin");
        return StatusCode((int)_householdService.AddToHousehold(householdId, userId, requester.Identity.Name,
            isAdmin, role));
    }
    
    [HttpPatch]
    public IActionResult RemoveFromHousehold(string householdId, string userId)
    {
        var requester = HttpContext.User;
        if (requester.Identity?.IsAuthenticated != true || requester.Identity.Name == null) return Unauthorized();
        
        var isAdmin = requester.IsInRole("Admin");
        return StatusCode((int)_householdService.RemoveFromHousehold(householdId, userId,
            requester.Identity.Name, isAdmin));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult Create(string name)
    {
        return StatusCode((int)_householdService.Create(name));
    }

    [HttpPut]
    public IActionResult Update(Household household)
    {
        var requester = HttpContext.User;
        if (requester.Identity?.IsAuthenticated != true || requester.Identity.Name == null) return Unauthorized();
        
        var isAdmin = requester.IsInRole("Admin");
        return StatusCode((int)_householdService.Update(household, requester.Identity.Name, isAdmin));

    }

    [HttpDelete]
    public IActionResult Delete(string householdId)
    {
        var requester = HttpContext.User;
        if (requester.Identity?.IsAuthenticated != true || requester.Identity.Name == null) return Unauthorized();
        
        var isAdmin = requester.IsInRole("Admin");
        return StatusCode((int)_householdService.Delete(householdId, requester.Identity.Name, isAdmin));
    }
}