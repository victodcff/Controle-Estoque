using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PainelBotecos.Models;

namespace PainelBotecos.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>, IDataProtectionKeyContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Restaurante> Restaurantes => Set<Restaurante>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<MovimentoEstoque> Movimentos => Set<MovimentoEstoque>();
    public DbSet<ListaCompra> ListasCompra => Set<ListaCompra>();
    public DbSet<ItemLista> ItensLista => Set<ItemLista>();

    // Guarda as chaves de login no banco: o tablet continua logado mesmo após novo deploy.
    public DbSet<DataProtectionKey> DataProtectionKeys => Set<DataProtectionKey>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<ApplicationUser>().Property(u => u.Nome).HasMaxLength(80);

        b.Entity<Restaurante>(e =>
        {
            e.Property(r => r.Nome).HasMaxLength(80).IsRequired();
            e.Property(r => r.Cor).HasMaxLength(9);
        });

        b.Entity<Categoria>(e =>
        {
            e.Property(c => c.Nome).HasMaxLength(80).IsRequired();
            e.HasIndex(c => c.Nome).IsUnique();
        });

        b.Entity<Produto>(e =>
        {
            e.Property(p => p.Nome).HasMaxLength(120).IsRequired();
            e.Property(p => p.EstoqueMinimo).HasPrecision(12, 2);
            e.Property(p => p.EstoqueIdeal).HasPrecision(12, 2);
            e.Property(p => p.Unidade).HasConversion<int>();
            e.HasOne(p => p.Restaurante).WithMany(r => r.Produtos)
                .HasForeignKey(p => p.RestauranteId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(p => p.Categoria).WithMany()
                .HasForeignKey(p => p.CategoriaId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(p => new { p.RestauranteId, p.Nome }).IsUnique();
        });

        b.Entity<MovimentoEstoque>(e =>
        {
            e.Property(m => m.Quantidade).HasPrecision(12, 2);
            e.Property(m => m.Tipo).HasConversion<int>();
            e.Property(m => m.UsuarioNome).HasMaxLength(80);
            e.HasOne(m => m.Produto).WithMany()
                .HasForeignKey(m => m.ProdutoId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(m => new { m.ProdutoId, m.Data });
        });

        b.Entity<ListaCompra>(e =>
        {
            e.HasOne(l => l.Restaurante).WithMany()
                .HasForeignKey(l => l.RestauranteId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(l => new { l.RestauranteId, l.Data }).IsUnique();
        });

        b.Entity<ItemLista>(e =>
        {
            e.Property(i => i.Quantidade).HasPrecision(12, 2);
            e.HasOne(i => i.ListaCompra).WithMany(l => l.Itens)
                .HasForeignKey(i => i.ListaCompraId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(i => i.Produto).WithMany()
                .HasForeignKey(i => i.ProdutoId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(i => new { i.ListaCompraId, i.ProdutoId }).IsUnique();
        });
    }
}
