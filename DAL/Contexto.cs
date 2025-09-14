using Microsoft.EntityFrameworkCore;

namespace entity_framework_lab_2.DAL;

public class Contexto: DbContext
{
    public Contexto(DbContextOptions<Contexto> options) : base(options) { }
    public DbSet<Models.Pessoa> Pessoas { get; set; }
    public DbSet<Models.Endereco> Enderecos { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Models.Pessoa>()
            .HasOne(p => p.Endereco)
            .WithOne(e => e.Pessoa)
            .HasForeignKey<Models.Endereco>(e => e.PessoaID);
        
        base.OnModelCreating(modelBuilder);
    }
}