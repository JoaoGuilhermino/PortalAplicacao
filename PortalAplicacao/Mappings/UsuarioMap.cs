using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PortalAplicacao.Entities;

namespace PortalAplicacao.Mappings
{
    public class UsuarioMap : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.ToTable("Usuario");
            builder.HasKey(u => u.Id);
            builder.Property(u => u.Nome).IsRequired().HasMaxLength(100).HasColumnName("NOME");
            builder.Property(u => u.Email).IsRequired().HasMaxLength(100).HasColumnName("EMAIL");
            builder.Property(u => u.Senha).IsRequired().HasMaxLength(100).HasColumnName("SENHA");

            builder.HasIndex(u => u.Email).IsUnique();
        }
    }
}
