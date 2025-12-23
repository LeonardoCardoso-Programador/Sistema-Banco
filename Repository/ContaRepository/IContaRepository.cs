using ApiBanco.Models;
using ApiBanco.Repository.ClientesRepository;
using Microsoft.EntityFrameworkCore;
using ApiBanco.Data;

namespace ApiBanco.Repository.ContaRepository
{
    public interface IContaRepository
    {
        Task<List<Conta>> GetAllAsync();        // Retorna todos os registros
        Task<Conta> GetByIdAsync(int id);       // Retorna um registro pelo ID
        Task AddAsync(Conta conta);            // Adiciona um registro
        Task UpdateContaAsync(Conta conta);   // Atualiza um registro

        Task<List<Conta>> GetContaPorCliente(int clienteId); // Retorna contas por ClienteId
        Task<bool> DeletarAsync(int id);

     
    }
}
