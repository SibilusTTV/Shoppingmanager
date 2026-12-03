using System.Net;
using Domain.Household;

namespace Application.IRepository;

public interface IGroceryRepository
{
    public Grocery? Get(string id);
    public Grocery[] GetAll(string householdId);
    public HttpStatusCode Create(Grocery grocery);
    public HttpStatusCode Update(Grocery grocery);
    public HttpStatusCode Delete(string id);
}