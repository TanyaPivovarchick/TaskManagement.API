namespace TaskManagement.Application.Interfaces
{
    public interface IAuthService
    {
        public Task RegisterAsync(string email, string password);
    }
}
