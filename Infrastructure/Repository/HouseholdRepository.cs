using System.Net;
using Application.IRepository;
using Domain.Household;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repository;

public class HouseholdRepository : IHouseholdRepository
{
    private readonly ILogger<HouseholdRepository> _logger;
    private readonly ConfigDbContext _configDbContext;

    public HouseholdRepository(ILogger<HouseholdRepository> logger, ConfigDbContext configDbContext)
    {
        _logger = logger;
        _configDbContext = configDbContext;
    }

    public Household? Get(string id)
    {
        try
        {
            lock (_configDbContext)
            {
                return _configDbContext.Households
                    .AsNoTracking()
                    .Include(h => h.GroceryLists)
                    .Include(h => h.Groceries)
                    .Include(h => h.Memberships)
                    .ThenInclude(m => m.User)
                    .FirstOrDefault(h => h.Id == id);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error when getting household");
            return null;
        }
    }

    public Household[] GetHouseholdsForUser(string userId)
    {
        try
        {
            lock (_configDbContext)
            {
                return _configDbContext.Households
                    .AsNoTracking()
                    .Where(h => h.Memberships.Any(m => m.UserId == userId))
                    .ToArray();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error when getting all households for user");
            return [];
        }
    }

    public Household[] GetAll()
    {
        try
        {
            lock (_configDbContext)
            {
                return _configDbContext.Households
                    .AsNoTracking()
                    .Include(h => h.Memberships)
                    .ThenInclude(m => m.User)
                    .ToArray();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error when getting all households");
            return [];
        }
    }

    public HttpStatusCode AddToHousehold(string householdId, HouseholdMembership membership)
    {
        try
        {
            lock (_configDbContext)
            {
                var household = _configDbContext.Households
                    .Include(h => h.Memberships)
                    .ThenInclude(m => m.User)
                    .FirstOrDefault(h => h.Id == householdId);
                if (household == null) return HttpStatusCode.NotFound;
                
                household.Memberships.Add(membership);
                _configDbContext.SaveChanges();
                
                return HttpStatusCode.OK;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error when adding user to household");
            return HttpStatusCode.InternalServerError;
        }
    }

    public HttpStatusCode RemoveFromHousehold(string householdId, string userId)
    {
        try
        {
            lock (_configDbContext)
            {
                var household = _configDbContext.Households
                    .Include(h => h.Memberships)
                    .ThenInclude(m => m.User)
                    .FirstOrDefault(h => h.Id == householdId);
                if (household == null) return HttpStatusCode.NotFound;
                
                var membership = household.Memberships.FirstOrDefault(m => m.User.Id == userId);
                if (membership == null) return HttpStatusCode.BadRequest;
                
                household.Memberships.Remove(membership);
                _configDbContext.SaveChanges();

                return HttpStatusCode.OK;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error when removing user from household");
            return HttpStatusCode.InternalServerError;
        }
    }
    
    public HttpStatusCode Create(string name)
    {
        try
        {
            lock (_configDbContext)
            {
                var household = new Household()
                {
                    Name = name
                };
                
                _configDbContext.Households.Add(household);
                _configDbContext.SaveChanges();

                return HttpStatusCode.Created;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error when creating household");
            return HttpStatusCode.InternalServerError;
        }
    }

    public HttpStatusCode Update(Household household)
    {
        try
        {
            lock (_configDbContext)
            {
                var householdDb = _configDbContext.Households
                    .FirstOrDefault(h => h.Id == household.Id);
                if (householdDb == null) return HttpStatusCode.NotFound;
            
                _configDbContext.Entry(householdDb).CurrentValues.SetValues(household);
                _configDbContext.SaveChanges();
            
                return HttpStatusCode.OK;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error when updating household");
            return HttpStatusCode.InternalServerError;
        }
    }

    public HttpStatusCode Delete(string householdId)
    {
        try
        {
            lock (_configDbContext)
            {
                var household = _configDbContext.Households
                    .Include(h => h.Memberships)
                    .FirstOrDefault(h => h.Id == householdId);
                if (household == null) return HttpStatusCode.NotFound;
                
                _configDbContext.Households.Remove(household);
                _configDbContext.SaveChanges();
                
                return HttpStatusCode.OK;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error when deleting household");
            return HttpStatusCode.InternalServerError;
        }
    }
}