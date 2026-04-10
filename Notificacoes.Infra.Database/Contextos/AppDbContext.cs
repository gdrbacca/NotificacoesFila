using Microsoft.EntityFrameworkCore;
using Notificacoes.Dominio.Interfaces;
using Notificacoes.Dominio.Modelos;
using Notificacoes.Worker.Modelos;
using Shared.Dominio.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notificacoes.Infra.Database.Contextos;

public class AppDbContext: DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public override int SaveChanges()
    {
        AjustarTimestamps();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        AjustarTimestamps();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void AjustarTimestamps()
    {
        var agoraUtc = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries())
        {
            // DataCriacao -> só na inserção
            if (entry.Entity is IDataCriacao criacao && entry.State == EntityState.Added)
            {
                criacao.DataCriacao = agoraUtc;
            }

            if (entry.Entity is IDataEmailEnviado emailEnviado && entry.State == EntityState.Added)
            {
                emailEnviado.DataEmailEnviado = agoraUtc;
            }
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>().ToTable("usuarios");
        modelBuilder.Entity<Usuario>().HasKey(u => u.id);
        modelBuilder.Entity<Usuario>().Property(u => u.id).HasColumnName("id").ValueGeneratedOnAdd();
        modelBuilder.Entity<Usuario>().Property(u => u.Nome).HasColumnName("NOME").IsRequired(true);
        modelBuilder.Entity<Usuario>().Property(u => u.Email).HasColumnName("EMAIL").IsRequired(true);
        modelBuilder.Entity<Usuario>().Property(x => x.DataCriacao)
            .HasColumnName("DATA_CRIACAO")
            .HasColumnType("datetime2(3)")
            .HasDefaultValueSql("GETUTCDATE()")
            .ValueGeneratedOnAdd()
            .IsRequired();

        modelBuilder.Entity<LogUsuario>().ToTable("log_usuarios");
        modelBuilder.Entity<LogUsuario>().HasKey(u => u.id);
        modelBuilder.Entity<LogUsuario>().Property(u => u.id).HasColumnName("id").ValueGeneratedOnAdd();
        modelBuilder.Entity<LogUsuario>().Property(u => u.Nome).HasColumnName("NOME").IsRequired(true);
        modelBuilder.Entity<LogUsuario>().Property(u => u.Email).HasColumnName("EMAIL").IsRequired(true);
        modelBuilder.Entity<LogUsuario>().Property(u => u.IdUsuario).HasColumnName("ID_USUARIO").IsRequired(true);
        modelBuilder.Entity<LogUsuario>().Property(x => x.DataEmailEnviado)
            .HasColumnName("DATA_EMAIL_ENVIADO")
            .HasColumnType("datetime2(3)")
            .HasDefaultValueSql("GETUTCDATE()")
            .ValueGeneratedOnAdd()
            .IsRequired();
    }

    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<LogUsuario> LogUsuarios { get; set; }
}
