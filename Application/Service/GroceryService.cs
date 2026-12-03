using System.Net;
using Application.IRepository;
using Application.IService;
using Domain.Household;

namespace Application.Service;

public class GroceryService : IGroceryService
{
    private readonly IGroceryRepository _groceryRepository;
    private readonly IHouseholdService _householdService;
    private readonly IGroceryListRepository _groceryListRepository;
    private readonly IProductRepository _productRepository;
    private readonly IMeasurementRepository _measureRepository;

    public GroceryService(IGroceryRepository groceryRepository, IHouseholdService householdService, IGroceryListRepository groceryListRepository, IProductRepository productRepository, IMeasurementRepository measureRepository)
    {
        _groceryRepository = groceryRepository;
        _householdService = householdService;
        _groceryListRepository = groceryListRepository;
        _productRepository = productRepository;
        _measureRepository = measureRepository;
    }
    
    public Grocery? Get(string id, string requesterName)
    {
        var grocery = _groceryRepository.Get(id);
        if (grocery == null) return null;
        if (!_householdService.IsMember(grocery.HouseholdId, requesterName)) return null;
        
        return grocery;
    }

    public Grocery[] GetAllByGroceryListId(string groceryListId, string requesterName)
    {
        var groceryList = _groceryListRepository.Get(groceryListId);
        
        if (groceryList == null || !_householdService.IsMember(groceryList.HouseholdId, requesterName)) return [];
        
        return _groceryRepository.GetAll(groceryList.HouseholdId);
    }

    public Grocery[] GetAllByHouseholdId(string householdId, string requesterName)
    {
        if (!_householdService.IsMember(householdId, requesterName)) return [];
        
        return _groceryRepository.GetAll(householdId);
    }

    public HttpStatusCode Create(Grocery grocery, string requesterName)
    {
        if (!_householdService.IsMember(grocery.HouseholdId, requesterName)) return HttpStatusCode.Forbidden;
        
        UpdateProducts(grocery.Products);

        return _groceryRepository.Create(grocery);
    }

    public HttpStatusCode Update(Grocery grocery, string requesterName)
    {
        if (!_householdService.IsMember(grocery.HouseholdId, requesterName)) return HttpStatusCode.Forbidden;
        
        UpdateProducts(grocery.Products);
        
        return _groceryRepository.Update(grocery);
    }

    public HttpStatusCode Delete(string id, string requesterName)
    {
        var grocery = _groceryRepository.Get(id);
        if (grocery == null) return HttpStatusCode.NotFound;
        
        if (!_householdService.IsMember(grocery.HouseholdId, requesterName)) return HttpStatusCode.Forbidden;
        
        return _groceryRepository.Delete(id);
    }

    private void UpdateProducts(List<Product> products)
    {
        foreach (var product in products)
        {
            var measurement = _measureRepository.Get(product.MeasurementId);
            if (measurement == null && product.Measurement != null)
            {
                _measureRepository.Create(product.Measurement);
            }

            product.Measurement = null;
            
            var productDb = _productRepository.Get(product.Id);
            if (productDb != null)
            {
                _productRepository.Update(product);
            }
            else
            {
                _productRepository.Create(product);
            }
        }
    }
}