using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PortalAplicacao.Dtos.Request;
using PortalAplicacao.Dtos.Response;
using PortalAplicacao.Entities;
using PortalAplicacao.Repositories;

namespace PortalAplicacao.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PropostaController : ControllerBase
    {
        [HttpPost]
        public IActionResult CreateProposta(PropostaRequest request)
        {
            var proposta = new Proposta
            {
                Descricao = request.Descricao,
                Preco = request.Preco,
                FornecedorId = request.FornecedorId,
                CotacaoId = request.CotacaoId
            };

            var propostaRepository = new PropostaRepository();
            propostaRepository.AddProposta(proposta);

            var response = new PropostaResponse
            {
                Id = proposta.Id,
                Descricao = proposta.Descricao,
                Preco = proposta.Preco,
                FornecedorId = proposta.FornecedorId,
                CotacaoId = proposta.CotacaoId,
                Deferido = proposta.Deferido
            };

            return Ok(response);

        }
        [HttpGet("{Id}")]
        public IActionResult GetPropostaById(Guid Id)
        {
            var propostaRepository = new PropostaRepository();
            var proposta = propostaRepository.GetPropostaById(Id);
            if (proposta == null)
            {
                return NotFound();
            }
            var response = new PropostaResponse
            {
                Id = proposta.Id,
                Descricao = proposta.Descricao,
                Preco = proposta.Preco,
                FornecedorId = proposta.FornecedorId,
                CotacaoId = proposta.CotacaoId,
                Deferido = proposta.Deferido
            };
            return Ok(response);
        }

        [HttpGet("GetCotacaoesByProposta/{cotacaoId}")]
        public IActionResult GetPropostasByCotacaoId(Guid cotacaoId)
        {
            var propostaRepository = new PropostaRepository();
            var propostas = propostaRepository.GetPropostasByCotacaoId(cotacaoId);
            var response = propostas.Select(proposta => new PropostaResponse
            {
                Id = proposta.Id,
                Descricao = proposta.Descricao,
                Preco = proposta.Preco,
                FornecedorId = proposta.FornecedorId,
                CotacaoId = proposta.CotacaoId,
                Deferido = proposta.Deferido
            }).ToList();
            return Ok(response);
        }
    }
}
