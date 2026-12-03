using System.Net;
using Application.IRepository;
using Domain.Household;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repository;

public class ProductRepository : IProductRepository
{
    private readonly ILogger<ProductRepository> _logger;
    private readonly ConfigDbContext _configDbContext;

    public ProductRepository(ILogger<ProductRepository> logger, ConfigDbContext configDbContext)
    {
        _logger = logger;
        _configDbContext = configDbContext;
    }

    public Product? Get(string id)
    {
        try
        {
            lock (_configDbContext)
            {
                return _configDbContext.Products
                    .AsNoTracking()
                    .Include(x => x.Measurement)
                    .FirstOrDefault(p => p.Id == id);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting product");
            return null;
        }
    }

    public Product[] GetAll(string groceryId)
    {
        try
        {
            lock (_configDbContext)
            {
                lock (_configDbContext)
                {
                    return _configDbContext.Products
                        .AsNoTracking()
                        .Include(x => x.Measurement)
                        .Where(p => p.GroceryId == groceryId)
                        .ToArray();
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting products");
            return [];
        }
    }

    public HttpStatusCode Create(Product product)
    {
        try
        {
            lock (_configDbContext)
            {
                _configDbContext.Products.Add(product);
                _configDbContext.SaveChanges();
                
                return HttpStatusCode.Created;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating product");
            return HttpStatusCode.InternalServerError;
        }
    }

    public HttpStatusCode Update(Product product)
    {
        try
        {
            lock (_configDbContext)
            {
                var productDb = _configDbContext.Products.FirstOrDefault(p => p.Id == product.Id);
                if (productDb == null) return HttpStatusCode.NotFound;
                
                _configDbContext.Entry(productDb).CurrentValues.SetValues(product);
                _configDbContext.SaveChanges();
                
                return HttpStatusCode.OK;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating product");
            return HttpStatusCode.InternalServerError;
        }
    }

    public HttpStatusCode Delete(string id)
    {
        try
        {
            lock (_configDbContext)
            {
                var productDb = _configDbContext.Products.FirstOrDefault(p => p.Id == id);
                if (productDb == null) return HttpStatusCode.NotFound;

                _configDbContext.Remove(productDb);
                _configDbContext.SaveChanges();

                return HttpStatusCode.OK;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting product");
            return HttpStatusCode.InternalServerError;
        }
    }
}