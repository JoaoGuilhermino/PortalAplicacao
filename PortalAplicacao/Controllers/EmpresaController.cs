using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PortalAplicacao.Dtos.Request;
using PortalAplicacao.Dtos.Response;
using PortalAplicacao.Repositories;

namespace PortalAplicacao.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpresaController : ControllerBase
    {
        [HttpPost]
        public IActionResult CreateEmpresa(EmpresaRequest request)
        {
            var empresa = new Entities.Empresa
            {
                Id = Guid.NewGuid(),
                Nome = request.Nome,
                Cnpj = request.Cnpj,
                Email = request.Email,
                Senha = request.Senha
            };

            var empresaRepository = new EmpresaRepository();
            empresaRepository.AddEmpresa(empresa);

            var response = new EmpresaResponse
            {
                Id = empresa.Id,
                Nome = empresa.Nome,
                Cnpj = empresa.Cnpj,
                Email = empresa.Email
            };

            return Ok(response);
        }

        [HttpPost("autenticar")]
        public IActionResult Autenticar(AutenticarDto request)
        {
            try
            {
                var empresaRepository = new EmpresaRepository();
                var empresa = empresaRepository.Autenticar(request);
                var empresaResponse = new EmpresaResponse
                {
                    Id = empresa.Id,
                    Nome = empresa.Nome,
                    Email = empresa.Email,
                    Cnpj = empresa.Cnpj

                };
                return Ok(empresaResponse);

            }
            catch(ApplicationException e){
                return StatusCode(400, e.Message);
            }
            catch(Exception e)
            {
                return StatusCode(500, "Erro na autenticão");
            }
        }
        


    }
   }
