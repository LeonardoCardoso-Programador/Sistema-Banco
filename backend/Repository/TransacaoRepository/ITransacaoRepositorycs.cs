using ApiBanco.Models;
using ApiBanco.Data;

namespace ApiBanco.Repository.TransacaoRepository
{
    public interface ITransacaoRepositorycs
    {

        Task<List<Transacao>> GetAsync();
        Task<Transacao?> GetByIdAsync(int id);
        Task<Transacao> CreateAsync(Transacao transacao);
        Task<Transacao?> UpdateAsync(Transacao transacao);
        Task<List<Transacao>> GetTransferenciasPorContaAsync(int contaId);


        Task<bool> DeleteAsync(int id);


    }
}



