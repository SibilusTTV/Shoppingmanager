namespace Application.IService;

public interface IMailService
{
    public Task SendAsync(string email, string subject, string html);
}