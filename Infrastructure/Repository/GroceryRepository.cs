using System.Net;
using Application.IRepository;
using Domain.Household;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repository;

public class GroceryRepository : IGroceryRepository
{
    private readonly ILogger<GroceryRepository> _logger;
    private readonly ConfigDbContext _configDbContext;

    public GroceryRepository(ILogger<GroceryRepository> logger, ConfigDbContext configDbContext)
    {
        _logger = logger;
        _configDbContext = configDbContext;
    }
    
    public Grocery? Get(string id)
    {
        try
        {
            lock (_configDbContext)
            {
                return _configDbContext.Groceries
                    .AsNoTracking()
                    .Include(g => g.Products)
                    .ThenInclude(p => p.Measurement)
                    .FirstOrDefault(g => g.Id == id);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting Grocery");
            return null;
        }
    }

    public Grocery[] GetAll(string householdId)
    {
        try
        {
            lock (_configDbContext)
            {
                return _configDbContext.Groceries
                    .AsNoTracking()
                    .Include(g => g.Products)
                    .ThenInclude(p => p.Measurement)
                    .Where(g => g.HouseholdId == householdId)
                    .ToArray();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting Groceries");
            return [];
        }
    }

    public HttpStatusCode Create(Grocery grocery)
    {
        try
        {
            lock (_configDbContext)
            {
                _configDbContext.Add(grocery);
                _configDbContext.SaveChanges();

                return HttpStatusCode.Created;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding Grocery");
            return HttpStatusCode.InternalServerError;
        }
    }

    public HttpStatusCode Update(Grocery grocery)
    {
        try
        {
            lock (_configDbContext)
            {
                var groceryDb = _configDbContext.Groceries.FirstOrDefault(g => g.Id == grocery.Id);
                if (groceryDb == null) return HttpStatusCode.NotFound;
                
                _configDbContext.Entry(groceryDb).CurrentValues.SetValues(grocery);
                _configDbContext.SaveChanges();
                
                return HttpStatusCode.OK;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating Grocery");
            return HttpStatusCode.InternalServerError;
        }
    }

    public HttpStatusCode Delete(string id)
    {
        try
        {
            lock (_configDbContext)
            {
                var groceryDb = _configDbContext.Groceries.FirstOrDefault(g => g.Id == id);
                if (groceryDb == null) return HttpStatusCode.NotFound;

                _configDbContext.Groceries.Remove(groceryDb);
                _configDbContext.SaveChanges();

                return HttpStatusCode.OK;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting Grocery");
            return HttpStatusCode.InternalServerError;
        }
    }
}