using System.Net;
using Domain.ShoppingList;

namespace Application.IService;

public interface IStoreService
{
    public Store[] GetAll();
    public Store? Get(string id);
    public HttpStatusCode Create(Store store);
}