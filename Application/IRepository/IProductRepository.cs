using System.Net;
using Domain.Household;

namespace Application.IRepository;

public interface IProductRepository
{
    public Product? Get(string id);
    public Product[] GetAll(string groceryId);
    public HttpStatusCode Create(Product product);
    public HttpStatusCode Update(Product product);
    public HttpStatusCode Delete(string id);
}