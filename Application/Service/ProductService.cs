using System.Net;
using Application.IRepository;
using Application.IService;
using Domain.Household;
using Domain.MasterData;
namespace Application.Service;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly IHouseholdService _householdService;
    private readonly IGroceryListRepository _groceryListRepository;
    private readonly IMeasurementService _measurementService;

    public ProductService(IProductRepository productRepository,
        IHouseholdService householdService,
        IGroceryListRepository groceryListRepository,
        IMeasurementService measurementService)
    {
        _productRepository = productRepository;
        _householdService = householdService;
        _groceryListRepository = groceryListRepository;
        _measurementService = measurementService;
    }
    
    public Product? Get(string id, string householdId, string requesterName)
    {
        if (!_householdService.IsMember(householdId, requesterName)) return null;
        return _productRepository.Get(id);
    }

    public Product[] GetAllByGroceryListId(string groceryListId, string groceryId, string requesterName)
    {
        var groceryList = _groceryListRepository.Get(groceryListId);
        if (groceryList == null || !_householdService.IsMember(groceryList.HouseholdId, requesterName)) return [];

        return _productRepository.GetAll(groceryId);
    }

    public HttpStatusCode Create(Product product, string householdId, string requesterName)
    {
        if (!_householdService.IsMember(householdId, requesterName)) return HttpStatusCode.Forbidden;

        var measurement = _measurementService.Get(product.MeasurementId);
        if (measurement == null && product.Measurement != null)
        {
            _measurementService.Create(product.Measurement);
        }

        product.Measurement = null;
        
        return _productRepository.Create(product);
    }

    public HttpStatusCode Update(Product product, string householdId, string requesterName)
    {
        if (!_householdService.IsMember(householdId, requesterName)) return HttpStatusCode.Forbidden;

        var measurement = _measurementService.Get(product.MeasurementId);
        if (measurement == null && product.Measurement != null)
        {
            _measurementService.Create(product.Measurement);
        }

        product.Measurement = null;
        
        return _productRepository.Update(product);
    }

    public HttpStatusCode Delete(string id, string householdId, string requesterName)
    {
        if (!_householdService.IsMember(householdId, requesterName)) return HttpStatusCode.Forbidden;
        
        return _productRepository.Delete(id);
    }
}