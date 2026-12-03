using System.Net;
using Domain.MasterData;

namespace Application.IService;

public interface IMeasurementService
{
    public Measurement[] GetAll();
    public Measurement? Get(string id);
    public HttpStatusCode Create(Measurement measurement);
    public HttpStatusCode Update(Measurement measurement);
    public HttpStatusCode Delete(string id);
}