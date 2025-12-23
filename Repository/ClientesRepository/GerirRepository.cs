using ApiBanco.Data;
using ApiBanco.Models;
using ApiBanco.Repository.ClientesRepository;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

public class GerirRepository<T> : IGeririRepository<T> where T : class
{
    private readonly AppDbContext _context;
    private readonly DbSet<T> _dbSet;

    public GerirRepository(AppDbContext context)
    {
        _context = context;
        _dbSet = _context.Set<T>();
    }

    // Genéricos
    public async Task<List<T>> GetAllAsync() => await _dbSet.ToListAsync();
    public async Task<T?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);
    public async Task DeleteAsync(T entity)
    {
        _dbSet.Remove(entity);
        await _context.SaveChangesAsync();
    }

    // Somente para Cliente
    public async Task AddAsync(Cliente cliente)
    {
        await _context.clientes.AddAsync(cliente);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsyncCliente(int id, Cliente cliente)
    {
        var existente = await _context.clientes.FindAsync(id);
        if (existente == null) return;

        existente.Nome = cliente.Nome;
        // outros campos...
        await _context.SaveChangesAsync();
    }
}
