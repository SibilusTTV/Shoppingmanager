using System.Net;
using Domain.ShoppingList;

namespace Application.IRepository;

public interface IStoreRepository
{
    public Store[] GetAll();
    public Store? Get(string id);
    public HttpStatusCode Create(Store store);
}