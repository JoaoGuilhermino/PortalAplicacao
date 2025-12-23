using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PortalAplicacao.Entities;

namespace PortalAplicacao.Mappings
{
    public class EmpresaMap : IEntityTypeConfiguration<Empresa>
    {
        public void Configure(EntityTypeBuilder<Empresa> builder)
        {
            builder.ToTable("Empresa");
            builder.HasKey(e => e.Id);
            builder.Property(e=> e.Email).IsRequired().HasMaxLength(200).HasColumnName("EMAIL");
            builder.Property(e=> e.Senha).IsRequired().HasMaxLength(200).HasColumnName("SENHA");
            builder.Property(e => e.Nome).IsRequired().HasMaxLength(100).HasColumnName("NOME");
            builder.Property(e => e.Cnpj).IsRequired().HasMaxLength(14).HasColumnName("CNPJ");

            builder.HasIndex(e => e.Cnpj);
        }
    }
}
