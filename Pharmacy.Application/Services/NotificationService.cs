namespace Pharmacy.Application.Services
{
    public interface INotificationService
    {
        void Send(string title, string message);
    }
}
