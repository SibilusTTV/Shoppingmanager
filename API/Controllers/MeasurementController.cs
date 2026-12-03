
using Application.IRepository;
using Application.IService;
using Domain.MasterData;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]/[action]")]
public class MeasurementController : ControllerBase
{
    private readonly ILogger<MeasurementController> _logger;
    private readonly IMeasurementService _measurementService;

    public MeasurementController(ILogger<MeasurementController> logger, IMeasurementService measurementService)
    {
        _logger = logger;
        _measurementService = measurementService;
    }

    [HttpGet]
    public Measurement[] GetAll()
    {
        var requester = HttpContext.User;
        if (requester.Identity?.IsAuthenticated != true) return [];
        
        return _measurementService.GetAll();
    }

    [HttpGet]
    public Measurement? Get(string id)
    {
        var requester = HttpContext.User;
        if (requester.Identity?.IsAuthenticated != true) return null;
        
        return _measurementService.Get(id);
    }
}