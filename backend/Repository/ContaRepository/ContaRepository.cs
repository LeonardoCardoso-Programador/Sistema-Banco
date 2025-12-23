using ApiBanco.Models;
using ApiBanco.Repository.ClientesRepository;
using Microsoft.EntityFrameworkCore;
using ApiBanco.Data;

namespace ApiBanco.Repository.ContaRepository
{
    public class ContaRepository : IContaRepository
    {
        private readonly AppDbContext _context;

        public ContaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Conta>> GetAllAsync()
            => await _context.contas.ToListAsync();

        public async Task<Conta?> GetByIdAsync(int id)
            => await _context.contas.FindAsync(id);

        public async Task AddAsync(Conta conta)
        {
            _context.contas.Add(conta);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateContaAsync(Conta conta)
        {
            var existente = await _context.contas.FindAsync(conta.ContaId);
            if (existente == null) return;

            _context.Entry(existente).CurrentValues.SetValues(conta);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Conta>> GetContaPorCliente(int clienteId)
        {
            return await _context.contas
                .Where(t => t.ClienteId == clienteId)
                .OrderByDescending(t => t.Saldo)
                .ToListAsync();
        }


        public async Task<bool> DeletarAsync(int id)
        {
            var conta = await _context.contas.FindAsync(id);
            if (conta == null) return false;

            _context.contas.Remove(conta);
            await _context.SaveChangesAsync();
            return true;
        }
    }

}
