using ApiBanco.Models;

namespace ApiBanco.Services.TransacaoService
{
    public interface ITransacaoService
    {
        Task<List<TransacaoDto>> GetTrans();
        Task<TransacaoDto?> GetByIdTrans(int id);
        Task<TransacaoDto> CreateTrans(TransacaoDto transacao);

        Task<List<TransacaoDto>> GetTransferenciasPorContaAsync(int contaId);
        Task<bool> DeleteTrans(int id);


    }
}
