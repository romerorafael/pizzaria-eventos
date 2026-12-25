using Microsoft.EntityFrameworkCore;
using Pedidos.Dominio;

namespace Pedidos.Infraestrutura;

public sealed class PedidosDbContext : DbContext
{
    public PedidosDbContext(DbContextOptions<PedidosDbContext> options) : base(options)
    {
    }

    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<EventoPendente> EventosPendentes => Set<EventoPendente>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pedido>().ToTable("pedidos");
        modelBuilder.Entity<EventoPendente>().ToTable("eventos_pendentes");
    }
}