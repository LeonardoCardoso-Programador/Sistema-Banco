using ApiBanco.Models;

namespace ApiBanco.Services.ContaServices
{
    public interface IContaServices
    {
        Task<List<Conta>> GetAllContaAsync();

        Task<Conta?> GetContaByIdAsync(int id);

        Task<ContaCreateDto> CreateContaAsync(ContaCreateDto conta);

        Task<ContaDto?> UpdateContaAsync(int id, ContaDto conta);

        Task<List<Conta>> GetContaPorCliente(int clienteId);


        Task<bool> DeleteContaAsync(int id);

    }
}
