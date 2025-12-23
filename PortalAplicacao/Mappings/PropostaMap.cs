using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PortalAplicacao.Entities;

namespace PortalAplicacao.Mappings
{
    public class PropostaMap : IEntityTypeConfiguration<Proposta>
    {
        public void Configure(EntityTypeBuilder<Proposta> builder)
        {
            builder.ToTable("Proposta");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Descricao).IsRequired().HasMaxLength(500).HasColumnName("DESCRICAO");
            builder.Property(p => p.Preco).IsRequired().HasColumnName("PRECO");
            builder.Property(p => p.Deferido).HasColumnName("DEFERIDO");

            builder.Property(p => p.CotacaoId).IsRequired().HasColumnName("COTACAO_ID");


            builder.HasOne(p => p.Fornecedor)
                .WithMany(x => x.Propostas)
                .HasForeignKey(x => x.FornecedorId);

            builder.HasOne(p => p.Cotacao)
                .WithMany(c => c.Propostas)
                .HasForeignKey(p => p.CotacaoId);


        }

    }
}
