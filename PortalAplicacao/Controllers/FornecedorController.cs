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
    public class FornecedorController : ControllerBase
    {
        [HttpPost]
        public IActionResult CreateFornecedor(FornecedorRequest request)
        {
             var fornecedor = new Fornecedor
             {
                 Nome = request.Nome,
                 Email = request.Email,
                 Senha = request.Senha,
                 Cnpj = request.Cnpj,
                 Nicho = request.Nicho
             };

            var fornecedorRepository = new FornecedorRepository();
            fornecedorRepository.AddFornecedor(fornecedor);

            var response = new FornecedorResponse
            {
                Id = fornecedor.Id,
                Nome = fornecedor.Nome,
                Email = fornecedor.Email,
                Cnpj = fornecedor.Cnpj,
                Nicho = fornecedor.Nicho
            };
            return Ok(response);
        }

        [HttpPost("autenticar")]
        public IActionResult Autenticar(AutenticarDto request)
        {
            try
            {
                var fornecedorRepository = new FornecedorRepository();
                var fornecedor = fornecedorRepository.Autenticar(request);
                var fornecedorResponse = new FornecedorResponse
                {
                    Id = fornecedor.Id,
                    Nome = fornecedor.Nome,
                    Email = fornecedor.Email,
                    Cnpj = fornecedor.Cnpj,
                    Nicho = fornecedor.Nicho

                };
                return Ok(fornecedorResponse);

            }
            catch (ApplicationException e)
            {
                return StatusCode(400, e.Message);
            }
            catch (Exception e)
            {
                return StatusCode(500, "Erro na autenticão");
            }
        }


    }
}
