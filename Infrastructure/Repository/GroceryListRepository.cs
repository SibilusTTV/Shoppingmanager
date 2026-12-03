using System.Net;
using Application.IRepository;
using Domain.ShoppingList;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repository;

public class GroceryListRepository : IGroceryListRepository
{
    private readonly ILogger<GroceryListRepository> _logger;
    private readonly ConfigDbContext _configDbContext;

    public GroceryListRepository(ILogger<GroceryListRepository> logger, ConfigDbContext configDbContext)
    {
        _logger = logger;
        _configDbContext = configDbContext;
    }

    public GroceryList? Get(string id)
    {
        try
        {
            lock (_configDbContext)
            {
                return _configDbContext.GroceryLists
                    .AsNoTracking()
                    .Include(g => g.ListItems)
                    .ThenInclude(l => l.Grocery)
                    .Include(g => g.ListItems)
                    .ThenInclude(l => l.Grocery!)
                    .ThenInclude(g => g.Products)
                    .ThenInclude(p => p.Measurement)
                    .Include(g => g.ListItems)
                    .ThenInclude(l => l.Product!)
                    .ThenInclude(p => p.Measurement)
                    .Include(g => g.ListItems.OrderBy(li => li.ItemStore))
                    .ThenInclude(l => l.ItemStore)
                    .FirstOrDefault(g => g.Id == id);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting Grocery List");
            return null;
        }
    }

    public HttpStatusCode Create(string name, string householdId)
    {
        try
        {
            lock (_configDbContext)
            {
                _configDbContext.GroceryLists.Add(new GroceryList
                {
                    Name = name,
                    HouseholdId = householdId
                });
                _configDbContext.SaveChanges();

                return HttpStatusCode.Created;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating Grocery List");
            return HttpStatusCode.InternalServerError;
        }
    }

    public HttpStatusCode Update(GroceryList groceryList)
    {
        try
        {
            lock (_configDbContext)
            {
                var groceryListDb = _configDbContext.GroceryLists
                    .FirstOrDefault(g => g.Id == groceryList.Id);
                if (groceryListDb == null) return HttpStatusCode.NotFound;
                
                _configDbContext.Entry(groceryListDb).CurrentValues.SetValues(groceryList);
                _configDbContext.SaveChanges();
                
                return HttpStatusCode.OK;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating Grocery List");
            return HttpStatusCode.InternalServerError;
        }
    }

    public HttpStatusCode Delete(string id)
    {
        try
        {
            lock (_configDbContext)
            {
                var groceryListDb = _configDbContext.GroceryLists
                    .FirstOrDefault(g => g.Id == id);
                if (groceryListDb == null) return HttpStatusCode.NotFound;
                
                _configDbContext.GroceryLists.Remove(groceryListDb);
                _configDbContext.SaveChanges();
                
                return HttpStatusCode.OK;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting Grocery List");
            return HttpStatusCode.InternalServerError;
        }
    }

    public HttpStatusCode AddListItem(ListItem listItem)
    {
        try
        {
            lock (_configDbContext)
            {
                var groceryListDb = _configDbContext.GroceryLists
                    .Include(g => g.ListItems)
                    .FirstOrDefault(g => g.Id == listItem.GroceryListId);
                if (groceryListDb == null) return HttpStatusCode.NotFound;
                
                _configDbContext.ListItems.Add(listItem);
                
                _configDbContext.SaveChanges();
                
                return HttpStatusCode.OK;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding List Item to Grocery List");
            return HttpStatusCode.InternalServerError;
        }
    }

    public HttpStatusCode UpdateListItem(ListItem listItem)
    {
        try
        {
            lock (_configDbContext)
            {
                var listItemDb = _configDbContext.ListItems
                    .Include(l => l.Grocery)
                    .FirstOrDefault(l => l.Id == listItem.Id);
                if (listItemDb == null) return HttpStatusCode.NotFound;
                
                _configDbContext.Entry(listItemDb).CurrentValues.SetValues(listItem);
                _configDbContext.SaveChanges();
                
                return HttpStatusCode.OK;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing List Item to Grocery List");
            return HttpStatusCode.InternalServerError;
        }
    }

    public HttpStatusCode RemoveListItem(string id, string groceryListId)
    {
        try
        {
            lock (_configDbContext)
            {
                var groceryListDb = _configDbContext.GroceryLists
                    .Include(g => g.ListItems)
                    .FirstOrDefault(g => g.Id == groceryListId);
                if (groceryListDb == null) return HttpStatusCode.NotFound;
                
                var listItemDb = groceryListDb.ListItems.FirstOrDefault(l => l.Id == id);
                if (listItemDb == null) return HttpStatusCode.NotFound;
                
                groceryListDb.ListItems.Remove(listItemDb);
                _configDbContext.SaveChanges();
                
                return HttpStatusCode.OK;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing List Item to Grocery List");
            return HttpStatusCode.InternalServerError;
        }
    }
}