using System;
using ApiBanco.Models;
using ApiBanco.Repository.ClientesRepository;
using ApiBanco.Validacoes;

namespace ApiBanco.Services.ClienteServices
{
    public class ClienteServices : IClienteServices
    {
        private readonly IGeririRepository<Cliente> _repository;

        public ClienteServices(IGeririRepository<Cliente> repository)
        {
            _repository = repository;
        }

        public async Task<List<Cliente>> GetAllClientesAsync()
        {
            return await _repository.GetAllAsync();
        }
        // Obter tarefa pelo ID
        public async Task<Cliente?> GetClienteByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<ClienteDto> CreateClienteAsync(ClienteDto clienteDto)
        {
            // Validações
            if (string.IsNullOrWhiteSpace(clienteDto.Nome))
                throw new Exception("O nome é obrigatório.");
            if (!ValidarCliente.EmailValido(clienteDto.Email))
                throw new Exception("Email inválido.");
            if (!ValidarCliente.TelefoneValido(clienteDto.Telefone))
                throw new Exception("Telefone inválido. Deve conter 9 dígitos.");
            if (!ValidarCliente.NifValido(clienteDto.Nif))
                throw new Exception("NIF inválido. Deve conter 9 dígitos.");

            var cliente = new Cliente
            {
                Nome = clienteDto.Nome,
                Email = clienteDto.Email,
                Nif = clienteDto.Nif,
                Telefone = clienteDto.Telefone
            };

            await _repository.AddAsync(cliente);

            return new ClienteDto
            {
                ClienteId = cliente.ClienteId,
                Nome = cliente.Nome,
                Email = cliente.Email,
                Nif = cliente.Nif,
                Telefone = cliente.Telefone
            };
        }


        public async Task<ClienteDto?> UpdateClienteAsync(int id, ClienteDto clienteDto)
        {
            var existente = await _repository.GetByIdAsync(id);
            if (existente == null) return null;

            // Validações
            if (string.IsNullOrWhiteSpace(clienteDto.Nome))
                throw new Exception("O nome é obrigatório.");
            if (!ValidarCliente.EmailValido(clienteDto.Email))
                throw new Exception("Email inválido.");
            if (!ValidarCliente.TelefoneValido(clienteDto.Telefone))
                throw new Exception("Telefone inválido. Deve conter 9 dígitos.");
            if (!ValidarCliente.NifValido(clienteDto.Nif))
                throw new Exception("NIF inválido. Deve conter 9 dígitos.");

            existente.Nome = clienteDto.Nome;
            existente.Email = clienteDto.Email;
            existente.Nif = clienteDto.Nif;
            existente.Telefone = clienteDto.Telefone;

            await _repository.UpdateAsyncCliente(id, existente);

            return new ClienteDto
            {
                ClienteId = existente.ClienteId,
                Nome = existente.Nome,
                Email = existente.Email,
                Nif = existente.Nif,
                Telefone = existente.Telefone
            };
        }

        public async Task<bool> DeleteClienteAsync(int id)
        {
            var existente = await _repository.GetByIdAsync(id);
            if (existente == null) return false;

            await _repository.DeleteAsync(existente);
            return true;
        }


    }
}
