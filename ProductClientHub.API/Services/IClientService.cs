using ProductClientHub.Communication.Requests;
using ProductClientHub.Communication.Responses;

namespace ProductClientHub.API.Services
{
    public interface IClientService
    {
        ResponseClientJson Create(RequestClientJson request);
        PaginatedResponseJson<ResponseClientJson> GetAll(string? search, int page, int pageSize);
        ResponseClientJson GetById(Guid id);
        ResponseClientJson Update(Guid id, RequestUpdateClientJson request);
        void Delete(Guid id);
    }
}