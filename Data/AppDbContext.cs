using Microsoft.EntityFrameworkCore;
using ApiBanco.Models;

namespace ApiBanco.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Representa a tabela Tarefas no banco
        public DbSet<Cliente> clientes { get; set; }
        public DbSet<Conta> contas { get; set; }
        public DbSet<Transacao> transacoes { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relação origem
            modelBuilder.Entity<Transacao>()
                .HasOne(t => t.Conta)
                .WithMany(c => c.Transacoes)
                .HasForeignKey(t => t.ContaId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relação destino (opcional)
            modelBuilder.Entity<Transacao>()
                .HasOne(t => t.ContaDestino)
                .WithMany()
                .HasForeignKey(t => t.ContaDestinoId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);  // torna opcional
        }


    }



}
