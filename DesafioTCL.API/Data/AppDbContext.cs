using DesafioTCL.API.Models;
using Microsoft.EntityFrameworkCore;

namespace DesafioTCL.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Tarefa> Tarefas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Tarefa>(entity =>
        {
            entity.HasKey(t => t.Id);

            entity.Property(t => t.Titulo)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(t => t.Descricao)
                .HasMaxLength(500);

            entity.Property(t => t.DataCriacao)
                .IsRequired();

            entity.Property(t => t.Status)
                .IsRequired();
        });
    }
}