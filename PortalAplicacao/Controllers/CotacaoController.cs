using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using PortalAplicacao.Dtos.Request;
using PortalAplicacao.Dtos.Response;
using PortalAplicacao.Entities;
using PortalAplicacao.Repositories;

namespace PortalAplicacao.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CotacaoController : ControllerBase
    {
        [HttpPost]
        public IActionResult CreateCotacao(CotacaoRequest request)
        {
           
            var cotacao = new Cotacao
            {
                Nome = request.Nome,
                Orcamento = request.Orcamento,
                Servico = request.Servico,
                Descricao = request.Descricao,
                EmpresaId = request.EmpresaId
            };

            var cotacaoRepository = new CotacaoRepository();
            cotacaoRepository.AddCotacao(cotacao);

            var response = new CotacaoResponse
            {
                Id = cotacao.Id,
                Nome = cotacao.Nome,
                Orcamento = cotacao.Orcamento,
                Servico = cotacao.Servico,
                Descricao = cotacao.Descricao,
                EmpresaId =  cotacao.EmpresaId

            };
            return Ok(response);


        }

        [HttpGet]
        public IActionResult GetAllCotacoes()
        {
            var cotacaoRepository = new CotacaoRepository();
            var cotacoes = cotacaoRepository.GetAllCotacoes();
            var response = cotacoes.Select(cotacao => new CotacaoResponse
            {
                Id = cotacao.Id,
                Nome = cotacao.Nome,
                Orcamento = cotacao.Orcamento,
                Servico = cotacao.Servico,
                Descricao = cotacao.Descricao,
                EmpresaId = cotacao.EmpresaId
            }).ToList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        public IActionResult GetEmpresaById(Guid id)
        {
            var cotacaoRepository = new CotacaoRepository();
            var cotacao = cotacaoRepository.GetCotacaoById(id);
            if (cotacao == null)
            {
                return NotFound();
            }
            var response = new CotacaoResponse
            {
                Id = cotacao.Id,
                Nome = cotacao.Nome,
                Orcamento = cotacao.Orcamento,
                Servico = cotacao.Servico,
                Descricao = cotacao.Descricao,
                EmpresaId = cotacao.EmpresaId
            };
            return Ok(response);


        }

        [HttpDelete]
        public IActionResult DeleteCotacao(Guid id)
        {
            var cotacaoRepository = new CotacaoRepository();
            var cotacao = cotacaoRepository.GetCotacaoById(id);
            if (cotacao == null)
            {
                return NotFound();
            }
            cotacaoRepository.DeleteCotacao(cotacao);
            return NoContent();
        }

        [HttpGet("GetCotacoesByIdEmpresa/{EmpresaId}")]
        public IActionResult GetCotacoesByEmpresaId(Guid EmpresaId)
        {
            var cotacaoRepository = new CotacaoRepository();
            try
            {
                var listaCotacoes = cotacaoRepository.GetCotacaoByIdEmpresa(EmpresaId);

                // Mapear para response
                var response = listaCotacoes.Select(cotacao => new CotacaoResponse
                {
                    Id = cotacao.Id,
                    Nome = cotacao.Nome,
                    Orcamento = cotacao.Orcamento,
                    Servico = cotacao.Servico,
                    Descricao = cotacao.Descricao,
                    EmpresaId = cotacao.EmpresaId
                }).ToList();

                return Ok(response);
            }
            catch (Exception ex) { 
                return StatusCode(500, ex.Message);            
            }
            

        }
        [HttpPut("{id}")]
        public IActionResult UpdateCotacao(Guid id, CotacaoRequest request)
        {
            var cotacao = new Cotacao
            {
                Id = id,
                Nome = request.Nome,
                Orcamento = request.Orcamento,
                Servico = request.Servico,
                Descricao = request.Descricao,
                EmpresaId = request.EmpresaId
            };

            var cotacaoRepository = new CotacaoRepository();
            cotacaoRepository.UpdateCotacao(cotacao);

            var response = new CotacaoResponse
            {
                Id = cotacao.Id,
                Nome = cotacao.Nome,
                Orcamento = cotacao.Orcamento,
                Servico = cotacao.Servico,
                Descricao = cotacao.Descricao,
                EmpresaId = cotacao.EmpresaId

            };
            return Ok(response);

        }
    }
}
