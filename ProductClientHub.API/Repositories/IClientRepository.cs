using ProductClientHub.API.Models;

namespace ProductClientHub.API.Repositories
{
    public interface IClientRepository
    {
        void Add(Client client);
        List<Client> GetAll(string? search, int page, int pageSize);
        int Count(string? search);
        Client? GetById(Guid id);
        Client? GetByEmail(string email);
        Client? GetByEmailExceptCurrent(string email, Guid id);
        void Update(Client client);
        void Delete(Client client);
    }
}
