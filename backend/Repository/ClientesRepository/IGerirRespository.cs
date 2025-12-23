using ApiBanco.Models;

namespace ApiBanco.Repository.ClientesRepository
{
    


    public interface IGeririRepository<T> where T : class
    {
        Task<List<T>> GetAllAsync();        // Retorna todos os registros
        Task<T> GetByIdAsync(int id);       // Retorna um registro pelo ID
        Task AddAsync(Cliente cliente);            // Adiciona um registro
        Task UpdateAsyncCliente(int id, Cliente cliente);   // Atualiza um registro
        Task DeleteAsync(T entity);     // Remove um registro
    }



}
