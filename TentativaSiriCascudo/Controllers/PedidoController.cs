using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TentativaSiriCascudo.DTOs;
using TentativaSiriCascudo.Repositories;
using TentativaSiriCascudo.Services;

namespace TentativaSiriCascudo.Controllers
{

    //📝estar entre [] indica q o nome é o nome do controller, nesse caso 'pedidos'

    //📝ControllerBase é uma classe nativa do.NET

    [Route("api/[controller]")]
    [ApiController]
    public class PedidosController : ControllerBase
    {

        //variavel de acesso ao banco
        private readonly IPedidoService _service;


        //injeção de dependencia
        public PedidosController(IPedidoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _service.ListarTudo());


        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Post(PedidoDTO pedidoDTO)
        {
            try
            {
                await _service.Criar(pedidoDTO);
                return Ok("Pedido adicionado");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
                //erro 400: servidor não entendeu ou recusou processar a sua solicitação devido a um problema no envio dos dados pelo navegador, aplicativo ou rede
            }
        }


        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, PedidoDTO pedidoDTO)
        {
            try
            {
                await _service.Atualizar(id, pedidoDTO);
                return Ok(new { mensagem = "Pedido atualizado com sucesso" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }


        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _service.Remover(id);
                return Ok(new { mensagem = "Pedido deletado com sucesso" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

    }

}