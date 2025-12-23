using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PortalAplicacao.Entities;

namespace PortalAplicacao.Mappings
{
    public class CotacaoMap : IEntityTypeConfiguration<Cotacao>
    {
        public void Configure(EntityTypeBuilder<Cotacao> builder)
        {
            builder.ToTable("Cotacao");
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Nome).IsRequired().HasMaxLength(100).HasColumnName("NOME");
            builder.Property(c => c.Orcamento).IsRequired().HasColumnName("ORCAMENTO");
            builder.Property(c => c.Servico).IsRequired().HasMaxLength(100).HasColumnName("SERVICO");
            builder.Property(c => c.Descricao).IsRequired().HasMaxLength(500).HasColumnName("DESCRICAO");
            builder.Property(c => c.EmpresaId).IsRequired().HasColumnName("EMPRESA_ID");

            builder.HasOne(c => c.Empresa)
                   .WithMany(e => e.Cotacao)
                   .HasForeignKey(c => c.EmpresaId);

            
                   

        }
    }
}
