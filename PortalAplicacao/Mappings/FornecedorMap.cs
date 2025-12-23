using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PortalAplicacao.Entities;

namespace PortalAplicacao.Mappings
{
    public class FornecedorMap : IEntityTypeConfiguration<Fornecedor>
    {
        public void Configure(EntityTypeBuilder<Fornecedor> builder)
        {
            builder.ToTable("Fornecedor");
            builder.HasKey(f => f.Id);
            builder.Property(f => f.Email).IsRequired().HasMaxLength(200).HasColumnName("EMAIL");
            builder.Property(f => f.Senha).IsRequired().HasMaxLength(200).HasColumnName("SENHA");
            builder.Property(f => f.Nome).IsRequired().HasMaxLength(100).HasColumnName("NOME");
            builder.Property(f => f.Cnpj).IsRequired().HasMaxLength(14).HasColumnName("CNPJ");
            builder.Property(f => f.Nicho).IsRequired().HasMaxLength(100).HasColumnName("NICHO");

            builder.HasIndex(f => f.Cnpj);
        }
    }
}
