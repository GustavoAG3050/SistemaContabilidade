using Microsoft.EntityFrameworkCore;
using tcc.Auditoria;
using tcc.cadastro;
using tcc.movimento;

namespace tcc.Data;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Funcionario> Funcionarios => Set<Funcionario>();
    public DbSet<Fornecedor> Fornecedores => Set<Fornecedor>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Item> Itens => Set<Item>();
    public DbSet<Venda> Vendas => Set<Venda>();
    public DbSet<ItemVenda> ItensVenda => Set<ItemVenda>();
    public DbSet<CompraFornecedor> ComprasFornecedor => Set<CompraFornecedor>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<AuditoriaLog> AuditoriaLogs => Set<AuditoriaLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.ToTable("Clientes");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).HasMaxLength(120).IsRequired();
            entity.Property(e => e.Cpf).HasMaxLength(11).IsRequired();
            entity.Property(e => e.Endereco).HasMaxLength(255).IsRequired();
            entity.Property(e => e.Telefone).HasMaxLength(20);
            entity.HasIndex(e => e.Cpf).IsUnique();
        });

        modelBuilder.Entity<Funcionario>(entity =>
        {
            entity.ToTable("Funcionarios");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).HasMaxLength(120).IsRequired();
            entity.Property(e => e.Cpf).HasMaxLength(11).IsRequired();
            entity.Property(e => e.Cargo).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Telefone).HasMaxLength(20);
            entity.HasIndex(e => e.Cpf).IsUnique();
        });

        modelBuilder.Entity<Fornecedor>(entity =>
        {
            entity.ToTable("Fornecedores");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.TipoCompra).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Cnpj).HasMaxLength(14).IsRequired();
            entity.Property(e => e.Endereco).HasMaxLength(255).IsRequired();
            entity.Property(e => e.Telefone).HasMaxLength(20).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(255).IsRequired();
            entity.HasIndex(e => e.Cnpj).IsUnique();
        });

        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.ToTable("Categorias");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).HasMaxLength(100).IsRequired();
            entity.HasIndex(e => e.Nome).IsUnique();
        });

        modelBuilder.Entity<Item>(entity =>
        {
            entity.ToTable("Itens");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).HasMaxLength(150).IsRequired();
            entity.Property(e => e.Descricao).HasMaxLength(500);
            entity.Property(e => e.CategoryId);
            entity.Property(e => e.ValorUnitario).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<Venda>(entity =>
        {
            entity.ToTable("Vendas");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.DataEmissao)
                .HasColumnType("timestamp")
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .ValueGeneratedOnAdd();

            entity.HasOne(v => v.Cliente)
                .WithMany()
                .HasForeignKey(v => v.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(v => v.Funcionario)
                .WithMany()
                .HasForeignKey(v => v.FuncionarioId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(v => v.Itens)
                .WithOne(i => i.Venda!)
                .HasForeignKey(i => i.VendaId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CompraFornecedor>(entity =>
        {
            entity.ToTable("ComprasFornecedor");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Quantidade).IsRequired();
            entity.Property(e => e.DataCompra).IsRequired();

            entity.HasOne<Fornecedor>()
                .WithMany()
                .HasForeignKey(e => e.FornecedorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<Item>()
                .WithMany()
                .HasForeignKey(e => e.ItemId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ItemVenda>(entity =>
        {
            entity.ToTable("ItensVenda");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.NomeProduto).HasMaxLength(150).IsRequired();
            entity.Property(e => e.ValorUnitario).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuarios");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).HasMaxLength(120).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Username).HasMaxLength(100).IsRequired();
            entity.Property(e => e.PasswordHash).HasMaxLength(255).IsRequired();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.Username).IsUnique();
        });

        modelBuilder.Entity<AuditoriaLog>(entity =>
        {
            entity.ToTable("AuditoriaLogs");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.UsuarioNome).HasMaxLength(120).IsRequired();
            entity.Property(e => e.UsuarioUsername).HasMaxLength(100).IsRequired();
            entity.Property(e => e.UsuarioEmail).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Acao).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Modulo).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Detalhes).HasMaxLength(2000);
            entity.HasIndex(e => e.DataHoraUtc);
            entity.HasIndex(e => e.UsuarioEmail);
            entity.HasIndex(e => e.Modulo);
        });
    }
}

