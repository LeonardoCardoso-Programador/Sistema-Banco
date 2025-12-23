

using ApiBanco.Models;

namespace ApiBanco.Services.ClienteServices
{
    public interface IClienteServices
    {
        Task<List<Cliente>> GetAllClientesAsync();

        Task<Cliente?> GetClienteByIdAsync(int id);

        Task<ClienteDto> CreateClienteAsync(ClienteDto cliente);

        Task<ClienteDto?> UpdateClienteAsync(int id, ClienteDto cliente);

        Task<bool> DeleteClienteAsync(int id);
    }
}
