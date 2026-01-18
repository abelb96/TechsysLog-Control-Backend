using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TechsysLog.Control.Infrastructure.Configuration;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> entity)
    {
        entity.ToTable("Usuarios");
        entity.HasKey(e => e.Id);

        entity.Property(e => e.Nome)
            .IsRequired()
            .HasMaxLength(200);

        entity.Property(e => e.Email)
            .IsRequired()
            .HasMaxLength(200);

        entity.HasIndex(e => e.Email)
            .IsUnique();

        entity.Property(e => e.SenhaHash)
            .IsRequired();

        entity.Property(e => e.Role)
            .IsRequired()
            .HasConversion<int>();

        entity.Property(e => e.CriadoEm)
            .IsRequired();

        entity.Property(e => e.AtualizadoEm);

        entity.Property(e => e.Ativo)
            .IsRequired();
    }
}
