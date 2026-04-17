using Microsoft.EntityFrameworkCore;
using ProductClientHub.API.Data;
using ProductClientHub.API.Models;

namespace ProductClientHub.API.Repositories
{
    public class ClientRepository : IClientRepository
    {
        private readonly ProductClientHubDbContext _context;

        public ClientRepository(ProductClientHubDbContext context)
        {
            _context = context;
        }

        public void Add(Client client)
        {
            _context.Clients.Add(client);
            _context.SaveChanges();
        }

        public List<Client> GetAll(string? search, int page, int pageSize)
        {
            var query = _context.Clients.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var normalizedSearch = search.Trim().ToLower();

                query = query.Where(c =>
                    c.Name.ToLower().Contains(normalizedSearch) ||
                    c.Email.ToLower().Contains(normalizedSearch));
            }

            return query
                .OrderBy(c => c.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }

        public int Count(string? search)
        {
            var query = _context.Clients.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var normalizedSearch = search.Trim().ToLower();

                query = query.Where(c =>
                    c.Name.ToLower().Contains(normalizedSearch) ||
                    c.Email.ToLower().Contains(normalizedSearch));
            }

            return query.Count();
        }

        public Client? GetById(Guid id)
        {
            return _context.Clients.FirstOrDefault(c => c.Id == id);
        }

        public Client? GetByEmail(string email)
        {
            return _context.Clients
                .FirstOrDefault(c => c.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }

        public Client? GetByEmailExceptCurrent(string email, Guid id)
        {
            return _context.Clients.FirstOrDefault(c =>
                c.Email.Equals(email, StringComparison.OrdinalIgnoreCase) &&
                c.Id != id);
        }

        public void Update(Client client)
        {
            _context.Clients.Update(client);
            _context.SaveChanges();
        }

        public void Delete(Client client)
        {
            _context.Clients.Remove(client);
            _context.SaveChanges();
        }
    }
}