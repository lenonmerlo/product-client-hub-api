using FluentAssertions;
using Moq;
using ProductClientHub.API.Models;
using ProductClientHub.API.Repositories;
using ProductClientHub.API.Services;
using ProductClientHub.Communication.Requests;
using ProductClientHub.Exceptions;

namespace ProductClientHub.Tests.Services
{
    public class ClientServiceTests
    {
        private readonly Mock<IClientRepository> _clientRepositoryMock;
        private readonly ClientService _clientService;

        public ClientServiceTests()
        {
            _clientRepositoryMock = new Mock<IClientRepository>();
            _clientService = new ClientService(_clientRepositoryMock.Object);
        }

        [Fact]
        public void Create_ShouldReturnClientResponse_WhenRequestIsValid()
        {
            // Arrange
            var request = new RequestClientJson
            {
                Name = "Lenon Merlo",
                Email = "lenon@email.com"
            };

            _clientRepositoryMock
                .Setup(repository => repository.GetByEmail(request.Email))
                .Returns((Client?)null);

            // Act
            var result = _clientService.Create(request);

            // Assert
            result.Should().NotBeNull();
            result.Name.Should().Be(request.Name);
            result.Email.Should().Be(request.Email);

            _clientRepositoryMock.Verify(repository => repository.Add(It.IsAny<Client>()), Times.Once);
        }

        [Fact]
        public void Create_ShouldThrowErrorOnValidationException_WhenEmailAlreadyExists()
        {
            // Arrange
            var request = new RequestClientJson
            {
                Name = "Harry Principe",
                Email = "harry2@example.com",
            };

            var existingClient = new Client
            {
                Id = Guid.NewGuid(),
                Name = "Outro Cliente",
                Email = request.Email,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _clientRepositoryMock
                .Setup(repository => repository.GetByEmail(request.Email))
                .Returns(existingClient);

            // Act
            Action act = () => _clientService.Create(request);

            // Assert
            act.Should().Throw<ErrorOnValidationException>()
                .WithMessage("Já existe um cliente cadastrado com esse e-mail.");

            _clientRepositoryMock.Verify(repository => repository.Add(It.IsAny<Client>()), Times.Never);
        }

        [Fact]
        public void GetById_ShouldReturnClient_WhenClientExists()
        {
            // Arrange
            var clientId = Guid.NewGuid();

            var client = new Client
            {
                Id = clientId,
                Name = "Harry Principe",
                Email = "harry2@example.com",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _clientRepositoryMock
                .Setup(repository => repository.GetById(clientId))
                .Returns(client);

            // Act
            var result = _clientService.GetById(clientId);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(clientId);
            result.Name.Should().Be(client.Name);
            result.Email.Should().Be(client.Email);
        }

        [Fact]
        public void GetById_ShouldThrowNotFoundException_WhenClientDoesNotExist()
        {
            // Arrange
            var clientId = Guid.NewGuid();

            _clientRepositoryMock
                .Setup(repository => repository.GetById(clientId))
                .Returns((Client?)null);

            // Act
            Action act = () => _clientService.GetById(clientId);

            // Assert
            act.Should().Throw<NotFoundException>()
                .WithMessage("Cliente não encontrado.");
        }

        [Fact]
        public void Delete_ShouldThrowNotFoundException_WhenClientDoesNotExist()
        {
            // Arrange
            var clientId = Guid.NewGuid();

            _clientRepositoryMock
                .Setup(repository => repository.GetById(clientId))
                .Returns((Client?)null);

            // Act
            Action act = () => _clientService.Delete(clientId);

            // Assert
            act.Should().Throw<NotFoundException>()
                .WithMessage("Cliente não encontrado.");
        }

        [Fact]
        public void Delete_ShouldCallRepository_WhenClientExists()
        {
            // Arrange
            var client = new Client
            {
                Id = Guid.NewGuid(),
                Name = "Lenon Merlo",
                Email = "lenon@email.com",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _clientRepositoryMock
                .Setup(repository => repository.GetById(client.Id))
                .Returns(client);

            // Act
            _clientService.Delete(client.Id);

            // Assert
            _clientRepositoryMock.Verify(repository => repository.Delete(client), Times.Once);
        }

        [Fact]
        public void Update_ShouldReturnUpdatedClient_WhenRequestIsValid()
        {
            // Arrange
            var clientId = Guid.NewGuid();

            var existingClient = new Client
            {
                Id = clientId,
                Name = "Nome Antigo",
                Email = "antigo@email.com",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var request = new RequestUpdateClientJson
            {
                Name = "Nome Novo",
                Email = "novo@email.com"
            };

            _clientRepositoryMock
                .Setup(repository => repository.GetById(clientId))
                .Returns(existingClient);

            _clientRepositoryMock
                .Setup(repository => repository.GetByEmailExceptCurrent(request.Email!, clientId))
                .Returns((Client?)null);

            // Act
            var result = _clientService.Update(clientId, request);

            // Assert
            result.Should().NotBeNull();
            result.Name.Should().Be("Nome Novo");
            result.Email.Should().Be("novo@email.com");

            _clientRepositoryMock.Verify(repository => repository.Update(existingClient), Times.Once);
        }

        [Fact]
        public void Update_ShouldThrowNotFoundException_WhenClientDoesNotExist()
        {
            // Arrange
            var clientId = Guid.NewGuid();
            var request = new RequestUpdateClientJson { Name = "Novo" };

            _clientRepositoryMock
                .Setup(repository => repository.GetById(clientId))
                .Returns((Client?)null);

            // Act
            Action act = () => _clientService.Update(clientId, request);

            // Assert
            act.Should().Throw<NotFoundException>()
                .WithMessage("Cliente não encontrado.");
        }

        [Fact]
        public void Update_ShouldThrowErrorOnValidation_WhenNewEmailAlreadyExists()
        {
            // Arrange
            var clientId = Guid.NewGuid();

            var existingClient = new Client
            {
                Id = clientId,
                Name = "Cliente",
                Email = "original@email.com",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var request = new RequestUpdateClientJson { Email = "duplicado@email.com" };

            _clientRepositoryMock
                .Setup(repository => repository.GetById(clientId))
                .Returns(existingClient);

            _clientRepositoryMock
                .Setup(repository => repository.GetByEmailExceptCurrent("duplicado@email.com", clientId))
                .Returns(new Client { Id = Guid.NewGuid(), Name = "Outro", Email = "duplicado@email.com" });

            // Act
            Action act = () => _clientService.Update(clientId, request);

            // Assert
            act.Should().Throw<ErrorOnValidationException>()
                .WithMessage("Já existe um cliente cadastrado com esse e-mail.");
        }

        [Fact]
        public void GetAll_ShouldReturnPaginatedResult()
        {
            // Arrange
            var clients = new List<Client>
            {
                new Client { Id = Guid.NewGuid(), Name = "Cliente A", Email = "a@email.com", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Client { Id = Guid.NewGuid(), Name = "Cliente B", Email = "b@email.com", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
            };

            _clientRepositoryMock
                .Setup(repository => repository.Count(null))
                .Returns(2);

            _clientRepositoryMock
                .Setup(repository => repository.GetAll(null, 1, 10))
                .Returns(clients);

            // Act
            var result = _clientService.GetAll(null, 1, 10);

            // Assert
            result.Should().NotBeNull();
            result.Items.Should().HaveCount(2);
            result.TotalCount.Should().Be(2);
            result.Page.Should().Be(1);
            result.PageSize.Should().Be(10);
            result.TotalPages.Should().Be(1);
        }

        [Fact]
        public void GetAll_ShouldThrowErrorOnValidation_WhenPageIsZero()
        {
            // Act
            Action act = () => _clientService.GetAll(null, 0, 10);

            // Assert
            act.Should().Throw<ErrorOnValidationException>()
                .WithMessage("O número da página deve ser maior que zero.");
        }

        [Fact]
        public void GetAll_ShouldThrowErrorOnValidation_WhenPageSizeIsZero()
        {
            // Act
            Action act = () => _clientService.GetAll(null, 1, 0);

            // Assert
            act.Should().Throw<ErrorOnValidationException>()
                .WithMessage("O tamanho da página deve ser maior que zero.");
        }
    }
}