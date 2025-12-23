using ApiBanco.Models;
using ApiBanco.Services;
using ApiBanco.Services.TransacaoService;
using Microsoft.AspNetCore.Mvc;

namespace ApiBanco.Controllers
{
    [ApiController]
    [Route("transacoes")]
    public class TransacoesController : ControllerBase
    {
        private readonly ITransacaoService _transacaoService;

        public TransacoesController(ITransacaoService transacaoService)
        {
            _transacaoService = transacaoService;
        }

        [HttpGet] // GET /transacoes
        public async Task<ActionResult<List<TransacaoDto>>> GetAll()
        {
            var transacoes = await _transacaoService.GetTrans();
            return Ok(transacoes);
        }


        // GET /transacoes/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<TransacaoDto>> GetById(int id)
        {
            var transacao = await _transacaoService.GetByIdTrans(id);
            if (transacao == null)
                return NotFound();

            return Ok(transacao);
        }

        [HttpPost]
        public async Task<ActionResult<TransacaoDto>> Create([FromBody] TransacaoDto dto)
        {
            try
            {
                var criada = await _transacaoService.CreateTrans(dto);
                return CreatedAtAction(nameof(GetById), new { id = criada.TransacaoId }, criada);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{contaId}/extrato")]
        public async Task<IActionResult> GetExtratoPorConta(int contaId)
        {
            var transacoes = await _transacaoService.GetTransferenciasPorContaAsync(contaId);

            if (transacoes == null || !transacoes.Any())
                return NoContent(); // 204 (opcional)

            return Ok(transacoes); // 200
        }


        // GET /transacoes/conta/5


        // DELETE /transacoes/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var deletada = await _transacaoService.DeleteTrans(id);
            if (!deletada)
                return NotFound();

            return NoContent();
        }
    }
}
