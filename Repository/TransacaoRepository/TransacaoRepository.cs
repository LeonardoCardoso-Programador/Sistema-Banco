using ApiBanco.Models;
using ApiBanco.Data;
using Microsoft.EntityFrameworkCore;

namespace ApiBanco.Repository.TransacaoRepository
{
    public class TransacaoRepository : ITransacaoRepositorycs
    {
        public readonly AppDbContext _context;

        public TransacaoRepository(AppDbContext context)
        {
            _context = context;
        }


        public async Task<List<Transacao>> GetAsync()
           => await _context.transacoes.ToListAsync();

        public async Task<Transacao?> GetByIdAsync(int id)
            => await _context.transacoes.FindAsync(id);

        public async Task<Transacao> CreateAsync(Transacao transacao)
        {
            _context.transacoes.Add(transacao);
            await _context.SaveChangesAsync();
            return transacao;
        }

        public async Task<Transacao?> UpdateAsync(Transacao transacao)
        {
            var existente = await _context.transacoes.FindAsync(transacao.TransacaoId);

            if (existente == null)
                return null;

            _context.Entry(existente).CurrentValues.SetValues(transacao);
            await _context.SaveChangesAsync();

            return existente;
        }


        public async Task<List<Transacao>> GetTransferenciasPorContaAsync(int contaId)
        {
            return await _context.transacoes
                .Where(t => t.ContaId == contaId)
                .OrderByDescending(t => t.Data)
                .ToListAsync();
        }

        public async Task<List<Transacao>>  GetExtratoPorConta(int contaId)
        {
            return await _context.transacoes
                .Where(t => t.ContaId == contaId )
                .OrderByDescending(t => t.Data)
                .ToListAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var transacao = await _context.transacoes.FindAsync(id);

            if (transacao == null)
                return false;

            _context.transacoes.Remove(transacao);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
