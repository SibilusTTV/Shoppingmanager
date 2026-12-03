using System.Net;
using Application.IRepository;
using Application.IService;
using Domain.MasterData;
using Microsoft.AspNetCore.Mvc;

namespace Application.Service;

public class MeasurementService : IMeasurementService
{
    private readonly IMeasurementRepository _measurementRepository;

    public MeasurementService(IMeasurementRepository measurementRepository)
    {
        _measurementRepository = measurementRepository;
    }
    
    public Measurement[] GetAll()
    {
        return _measurementRepository.GetAll();
    }

    public Measurement? Get(string id)
    {
        return _measurementRepository.Get(id);
    }

    public HttpStatusCode Create(Measurement measurement)
    {
        return _measurementRepository.Create(measurement);
    }

    public HttpStatusCode Update(Measurement measurement)
    {
        return _measurementRepository.Update(measurement);
    }

    public HttpStatusCode Delete(string id)
    {
        return _measurementRepository.Delete(id);
    }
}