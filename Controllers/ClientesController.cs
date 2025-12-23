using Microsoft.AspNetCore.Mvc;
using ApiBanco.Models;
using ApiBanco.Services.ClienteServices;

namespace ApiBanco.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ClientesController : ControllerBase
    {
        private readonly IClienteServices _clienteService;

        public ClientesController(IClienteServices clienteService)
        {
            _clienteService = clienteService;
        }

        // GET /clientes
        [HttpGet]
        public async Task<ActionResult<List<Cliente>>> GetAllClientes()
        {
            var clientes = await _clienteService.GetAllClientesAsync();
            return Ok(clientes);
        }

        // GET /clientes/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Cliente>> GetClienteById(int id)
        {
            var cliente = await _clienteService.GetClienteByIdAsync(id);
            if (cliente == null) return NotFound();
            return Ok(cliente);
        }

        // POST /clientes
        [HttpPost]
        public async Task<ActionResult<Cliente>> CreateCliente([FromBody] ClienteDto cliente)
        {
            try
            {
                var clienteCriado = await _clienteService.CreateClienteAsync(cliente);
                return CreatedAtAction(nameof(GetClienteById), new { id = clienteCriado.ClienteId }, clienteCriado);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT /clientes/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult<Cliente>> UpdateCliente(int id, [FromBody] ClienteDto cliente)
        {
            var clienteAtualizado = await _clienteService.UpdateClienteAsync(id, cliente);
            if (clienteAtualizado == null) return NotFound();
            return Ok(clienteAtualizado);
        }

        // DELETE /clientes/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteCliente(int id)
        {
            var deletado = await _clienteService.DeleteClienteAsync(id);
            if (!deletado) return NotFound();
            return NoContent();
        }
    }
}
