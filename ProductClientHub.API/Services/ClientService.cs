using ProductClientHub.API.Models;
using ProductClientHub.API.Repositories;
using ProductClientHub.Communication.Requests;
using ProductClientHub.Communication.Responses;
using ProductClientHub.Exceptions;

namespace ProductClientHub.API.Services
{
    public class ClientService : IClientService
    {
        private readonly IClientRepository _repository;

        public ClientService(IClientRepository repository)
        {
            _repository = repository;
        }

        public ResponseClientJson Create(RequestClientJson request)
        {
            var existingClient = _repository.GetByEmail(request.Email);

            if (existingClient is not null)
            {
                throw new ErrorOnValidationException("Já existe um cliente cadastrado com esse e-mail.");
            }

            var client = new Client
            {
                Id = Guid.NewGuid(),
                Name = request.Name.Trim(),
                Email = request.Email.Trim(),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _repository.Add(client);

            return MapToResponse(client);
        }

        public PaginatedResponseJson<ResponseClientJson> GetAll(string? search, int page, int pageSize)
        {
            if (page <= 0)
            {
                throw new ErrorOnValidationException("O número da página deve ser maior que zero.");
            }
            if (pageSize <= 0)
            {
                throw new ErrorOnValidationException("O tamanho da página deve ser maior que zero.");
            }

            var totalCount = _repository.Count(search);
            var items = _repository.GetAll(search, page, pageSize)
                .Select(MapToResponse)
                .ToList();

            return new PaginatedResponseJson<ResponseClientJson>
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            };
        }

        public ResponseClientJson GetById(Guid id)
        {
            var client = _repository.GetById(id);

            if (client is null)
            {
                throw new NotFoundException("Cliente não encontrado.");
            }

            return MapToResponse(client);
        }

        public ResponseClientJson Update(Guid id, RequestUpdateClientJson request)
        {
            var client = _repository.GetById(id);

            if (client is null)
            {
                throw new NotFoundException("Cliente não encontrado.");
            }

            var newName = string.IsNullOrWhiteSpace(request.Name) ? client.Name : request.Name.Trim();
            var newEmail = string.IsNullOrWhiteSpace(request.Email) ? client.Email : request.Email.Trim();

            if (!newEmail.Equals(client.Email, StringComparison.OrdinalIgnoreCase))
            {
                var existingClient = _repository.GetByEmailExceptCurrent(newEmail, id);

                if (existingClient is not null)
                {
                    throw new ErrorOnValidationException("Já existe um cliente cadastrado com esse e-mail.");
                }
            }

            client.Name = newName;
            client.Email = newEmail;
            client.UpdatedAt = DateTime.UtcNow;

            _repository.Update(client);

            return MapToResponse(client);
        }

        public void Delete(Guid id)
        {
            var client = _repository.GetById(id);

            if (client is null)
            {
                throw new NotFoundException("Cliente não encontrado.");
            }

            _repository.Delete(client);
        }

        private static ResponseClientJson MapToResponse(Client client)
        {
            return new ResponseClientJson
            {
                Id = client.Id,
                Name = client.Name,
                Email = client.Email,
                CreatedAt = client.CreatedAt,
                UpdatedAt = client.UpdatedAt
            };
        }
    }
}