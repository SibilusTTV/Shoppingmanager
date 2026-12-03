using System.Net;
using Application.IRepository;
using Domain.ShoppingList;
using Infrastructure.Context;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repository;

public class StoreRepository : IStoreRepository
{
    private readonly ILogger<StoreRepository> _logger;
    private readonly ConfigDbContext _configDbContext;

    public StoreRepository(ILogger<StoreRepository> logger, ConfigDbContext context)
    {
        _logger = logger;
        _configDbContext = context;
    }

    public Store[] GetAll()
    {
        try
        {
            lock (_configDbContext)
            {
                return _configDbContext.Stores.ToArray();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting stores.");
            return [];
        }
    }

    public Store? Get(string id)
    {
        try
        {
            lock (_configDbContext)
            {
                return _configDbContext.Stores.FirstOrDefault(x => x.Id == id);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting store.");
            return null;
        }
    }

    public HttpStatusCode Create(Store store)
    {
        try
        {
            lock (_configDbContext)
            {
                _configDbContext.Stores.Add(store);
                _configDbContext.SaveChanges();

                return HttpStatusCode.Created;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating store.");
            return HttpStatusCode.InternalServerError;
        }
    }
}