using System.Net;
using Application.IRepository;
using Domain.MasterData;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repository;

public class MeasurementRepository : IMeasurementRepository
{
    private readonly ILogger<MeasurementRepository> _logger;
    private readonly ConfigDbContext _configDbContext;

    public MeasurementRepository(ILogger<MeasurementRepository> logger, ConfigDbContext configDbContext)
    {
        _logger = logger;
        _configDbContext = configDbContext;
    }
    
    public Measurement[] GetAll()
    {
        try
        {
            lock (_configDbContext)
            {
                return _configDbContext.Measurements
                    .AsNoTracking()
                    .ToArray();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all measurements");
            return [];
        }
    }

    public Measurement? Get(string id)
    {
        try
        {
            lock (_configDbContext)
            {
                return _configDbContext.Measurements
                    .AsNoTracking()
                    .FirstOrDefault(m => m.Id == id);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting measurement");
            return null;
        }
    }

    public HttpStatusCode Create(Measurement measurement)
    {
        try
        {
            lock (_configDbContext)
            {
                _configDbContext.Measurements.Add(measurement);
                _configDbContext.SaveChanges();
                return HttpStatusCode.Created;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating measurement");
            return HttpStatusCode.InternalServerError;
        }
    }

    public HttpStatusCode Update(Measurement measurement)
    {
        try
        {
            lock (_configDbContext)
            {
                var measurementDb = _configDbContext.Measurements
                    .FirstOrDefault(m => m.Id == measurement.Id);

                if (measurementDb == null) return HttpStatusCode.NotFound;

                _configDbContext.Entry(measurementDb).CurrentValues.SetValues(measurement);
                _configDbContext.SaveChanges();
                return HttpStatusCode.OK;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating measurement");
            return HttpStatusCode.InternalServerError;
        }
    }

    public HttpStatusCode Delete(string id)
    {
        try
        {
            lock (_configDbContext)
            {
                var measurementDb = _configDbContext.Measurements
                    .FirstOrDefault(m => m.Id == id);
                
                if (measurementDb == null) return HttpStatusCode.NotFound;
                
                _configDbContext.Measurements.Remove(measurementDb);
                _configDbContext.SaveChanges();
                return HttpStatusCode.OK;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting measurement");
            return HttpStatusCode.InternalServerError;
        }
    }
}