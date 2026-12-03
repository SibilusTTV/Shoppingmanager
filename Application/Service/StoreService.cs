using System.Net;
using Application.IRepository;
using Application.IService;
using Domain.ShoppingList;

namespace Application.Service;

public class StoreService : IStoreService
{
    private readonly IStoreRepository _storeRepository;

    public StoreService(IStoreRepository storeRepository)
    {
        _storeRepository = storeRepository;
    }
    
    public Store[] GetAll()
    {
        return _storeRepository.GetAll();
    }

    public Store? Get(string id)
    {
        return _storeRepository.Get(id);
    }

    public HttpStatusCode Create(Store store)
    {
        return _storeRepository.Create(store);
    }
}