using Application.IService;

namespace Application.Service;

public class MailService : IMailService
{
    public Task SendAsync(string email, string subject, string html)
    {
        return Task.CompletedTask;
    }
}