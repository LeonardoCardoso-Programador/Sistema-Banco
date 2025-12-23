using Microsoft.AspNetCore.Mvc;
using ApiBanco.Models;
using ApiBanco.Services.ContaServices;

namespace ApiBanco.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ContaController : ControllerBase
    {
        private readonly IContaServices _contaService;

        public ContaController(IContaServices contaService)
        {
            _contaService = contaService;
        }

        // GET /contas
        [HttpGet]
        public async Task<ActionResult<List<ContaDto>>> GetAllContas()
        {
            var contas = await _contaService.GetAllContaAsync();
            return Ok(contas);
        }

        // GET /contas/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ContaDto>> GetContaById(int id)
        {
            var conta = await _contaService.GetContaByIdAsync(id);
            if (conta == null) return NotFound();
            return Ok(conta);
        }

        // POST /contas
        [HttpPost]
        public async Task<ActionResult<ContaDto>> CreateConta([FromBody] ContaCreateDto contaDto)
        {
            try
            {
                var novaConta = await _contaService.CreateContaAsync(contaDto);
                return CreatedAtAction(nameof(GetContaById), new { id = novaConta.ContaId }, novaConta);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT /contas/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult<ContaDto>> UpdateConta(int id, [FromBody] ContaDto contaDto)
        {
            try
            {
                var contaAtualizada = await _contaService.UpdateContaAsync(id, contaDto);
                if (contaAtualizada == null) return NotFound();
                return Ok(contaAtualizada);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{clienteId}/contaCliente")]
        public async Task<IActionResult> GetExtratoPorConta(int clienteId)
        {
            var contas = await _contaService.GetContaPorCliente(clienteId);

            if (contas == null || !contas.Any())
                return NoContent(); // 204 (opcional)

            return Ok(contas); // 200
        }


        // DELETE /contas/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteConta(int id)
        {
            var deletada = await _contaService.DeleteContaAsync(id);
            if (!deletada) return NotFound();
            return NoContent();
        }
    }
}
