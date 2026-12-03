using System.Net;
using Application.IRepository;
using Application.IService;
using Domain.Household;
using Domain.MasterData;
using Domain.ShoppingList;

namespace Application.Service;

public class GroceryListService : IGroceryListService
{
    private readonly IGroceryListRepository _groceryListRepository;
    private readonly IGroceryRepository _groceryRepository;
    private readonly IProductRepository _productRepository;
    private readonly IHouseholdService _householdService;
    private readonly IStoreService _storeService;
    private readonly IMeasurementRepository _measurementRepository;

    public GroceryListService(IGroceryListRepository groceryListRepository,
        IGroceryRepository groceryRepository,
        IHouseholdService householdService,
        IProductRepository productRepository,
        IStoreService storeService,
        IMeasurementRepository measurementRepository)
    {
        _groceryListRepository = groceryListRepository;
        _groceryRepository = groceryRepository;
        _householdService = householdService;
        _productRepository = productRepository;
        _storeService = storeService;
        _measurementRepository = measurementRepository;
    }
    
    public GroceryList? Get(string id, string requesterName)
    {
        var groceryList = _groceryListRepository.Get(id);
        if (groceryList == null) return null;
        
        if (!_householdService.IsMember(groceryList.HouseholdId, requesterName)) return null;
        
        return groceryList;
    }

    public HttpStatusCode Create(string name, string householdId, string requesterName)
    {
        if (!_householdService.IsMember(householdId, requesterName)) return HttpStatusCode.Forbidden;
        
        return _groceryListRepository.Create(name, householdId);
    }

    public HttpStatusCode Update(GroceryList groceryList, string requesterName)
    {
        if (!_householdService.IsMember(groceryList.HouseholdId, requesterName)) return HttpStatusCode.Forbidden;
        
        return _groceryListRepository.Update(groceryList);
    }

    public HttpStatusCode Delete(string id, string requesterName)
    {
        var groceryList = _groceryListRepository.Get(id);
        if (groceryList == null) return HttpStatusCode.NotFound;
        
        if (!_householdService.IsMember(groceryList.HouseholdId, requesterName)) return HttpStatusCode.Forbidden;
        
        return _groceryListRepository.Delete(id);
    }

    public HttpStatusCode AddListItem(ListItem listItem, string requesterName)
    {
        var groceryList = _groceryListRepository.Get(listItem.GroceryListId);
        if (groceryList == null) return HttpStatusCode.NotFound;
        
        if (!_householdService.IsMember(groceryList.HouseholdId, requesterName)) return HttpStatusCode.Forbidden;

        var objectReturn = UpdateOrCreateListItemObjects(listItem, groceryList.HouseholdId);
        
        if (objectReturn != HttpStatusCode.OK && objectReturn != HttpStatusCode.Created) return objectReturn;
        
        listItem.Grocery = null;
        listItem.Product = null;
        listItem.ItemStore = null;
        
        var code = _groceryListRepository.AddListItem(listItem);

        if (code != HttpStatusCode.OK) return code;
        
        groceryList = _groceryListRepository.Get(listItem.GroceryListId);
        if (groceryList != null)
        {
            return UpdateGroceryListPrice(groceryList);
        }

        return HttpStatusCode.OK;
    }

    public HttpStatusCode UpdateListItem(ListItem listItem, string requesterName)
    {
        var groceryList = _groceryListRepository.Get(listItem.GroceryListId);
        if (groceryList == null) return HttpStatusCode.NotFound;
        
        if (!_householdService.IsMember(groceryList.HouseholdId, requesterName)) return HttpStatusCode.Forbidden;

        var objectReturn = UpdateOrCreateListItemObjects(listItem, groceryList.HouseholdId);
        
        if (objectReturn != HttpStatusCode.OK && objectReturn != HttpStatusCode.Created) return objectReturn;
        
        listItem.Grocery = null;
        listItem.Product = null;
        listItem.ItemStore = null;
        
        var code = _groceryListRepository.UpdateListItem(listItem);

        if (code != HttpStatusCode.OK) return code;
        
        groceryList = _groceryListRepository.Get(listItem.GroceryListId);
        if (groceryList != null)
        {
            return UpdateGroceryListPrice(groceryList);
        }

        return HttpStatusCode.OK;
    }

    public HttpStatusCode RemoveListItem(string id, string groceryListId, string requesterName)
    {
        var groceryList = _groceryListRepository.Get(groceryListId);
        if (groceryList == null) return HttpStatusCode.NotFound;
        
        if (!_householdService.IsMember(groceryList.HouseholdId, requesterName)) return HttpStatusCode.Forbidden;
        
        return _groceryListRepository.RemoveListItem(id, groceryListId);
    }

    private HttpStatusCode UpdateOrCreateListItemObjects(ListItem listItem, string householdId)
    {
        var store = _storeService.Get(listItem.StoreId);
        if (store == null && listItem.ItemStore != null)
        {
            _storeService.Create(listItem.ItemStore);
        }

        if (listItem.Product != null)
        {
            var measurement = _measurementRepository.Get(listItem.Product.MeasurementId);

            if (measurement == null && listItem.Product.Measurement != null)
            {
                _measurementRepository.Create(listItem.Product.Measurement);
            }
        }
        
        var grocery = _groceryRepository.Get(listItem.GroceryId);
        if (grocery == null && listItem.Grocery != null)
        {
            grocery = listItem.Grocery;
            grocery.LastQuantity = listItem.Quantity;
            grocery.HouseholdId = householdId;

            grocery.Products = [];
        
            var code = _groceryRepository.Create(grocery);
            
            if (listItem.Product != null)
            {
                listItem.Product.Measurement = null;
                _productRepository.Create(listItem.Product);
            }

            return code;
        }
        else if (grocery != null)
        {
            grocery.LastQuantity = listItem.Quantity;
            
            var code = _groceryRepository.Update(grocery);
        
            var product = _productRepository.Get(listItem.ProductId);
            if (product == null && listItem.Product != null)
            {
                listItem.Product.Measurement = null;
                _productRepository.Create(listItem.Product);
            }
            else if (listItem.Product != null)
            {
                listItem.Product.Measurement = null;
                _productRepository.Update(listItem.Product);
            }

            return code;
        }
        else
        {
            return HttpStatusCode.NotFound;
        }
    }

    private HttpStatusCode UpdateGroceryListPrice(GroceryList groceryList)
    {
        var listPrice = 0.0;
        foreach (var newListItem in groceryList.ListItems)
        {
            listPrice += (newListItem.Product?.Price ?? 0) * newListItem.Quantity;
        }
        groceryList.ListPrice = listPrice;
        return _groceryListRepository.Update(groceryList);
    }
}