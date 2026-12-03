using Application.IService;
using Domain.ShoppingList;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;


[ApiController]
[Authorize]
[Route("api/[controller]/[action]")]
public class StoreController : ControllerBase
{
    private readonly ILogger<StoreController> _logger;
    private readonly IStoreService _storeService;

    public StoreController(ILogger<StoreController> logger, IStoreService storeService)
    {
        _logger = logger;
        _storeService = storeService;
    }

    [HttpGet]
    public Store[] GetAll()
    {
        var user = HttpContext.User;
        if (user.Identity?.IsAuthenticated != true) return [];
        
        return _storeService.GetAll();
    }
}