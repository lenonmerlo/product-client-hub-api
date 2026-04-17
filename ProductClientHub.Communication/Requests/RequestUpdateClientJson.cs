using System.ComponentModel.DataAnnotations;

namespace ProductClientHub.Communication.Requests
{
    public class RequestUpdateClientJson
    {
        public string? Name { get; set; }

        [EmailAddress(ErrorMessage = "O e-mail informado é inválido.")]
        public string? Email { get; set; }
    }
}
