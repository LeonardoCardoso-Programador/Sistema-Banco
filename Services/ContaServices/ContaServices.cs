using ApiBanco.Models;
using ApiBanco.Repository.ContaRepository;
using ApiBanco.Validacoes;

namespace ApiBanco.Services.ContaServices
{
    public class ContaServices : IContaServices
    {
        readonly   IContaRepository _repository;

        public ContaServices(IContaRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Conta>> GetAllContaAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Conta?> GetContaByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<ContaCreateDto> CreateContaAsync(ContaCreateDto contaDto)
        {
            // Validações
            if (!ValidarConta.NumeroContaValido(contaDto.NumeroConta))
                throw new Exception("Número da conta inválido. Deve conter 6 dígitos.");
            if (string.IsNullOrWhiteSpace(contaDto.TipoConta))
                throw new Exception("O tipo da conta é obrigatório.");
            if (contaDto.Saldo < 0)
                throw new Exception("O saldo não pode ser negativo.");
            if (contaDto.ClienteId <= 0)
                throw new Exception("ClienteId inválido.");

            var conta = new Conta
            {
                ContaId = contaDto.ContaId,
                NumeroConta = contaDto.NumeroConta,
                TipoConta = contaDto.TipoConta,
                Saldo = contaDto.Saldo,
                ClienteId = contaDto.ClienteId
            };

            await _repository.AddAsync(conta);

            return new ContaCreateDto
            {
                NumeroConta = conta.NumeroConta,
                TipoConta = conta.TipoConta,
                Saldo = conta.Saldo,
                ClienteId = conta.ClienteId
            };
        }


        public async Task<ContaDto?> UpdateContaAsync(int id, ContaDto contaDto)
        {
            var existingConta = await _repository.GetByIdAsync(id);
            if (existingConta == null)
                return null;

            // Validações
            if (string.IsNullOrWhiteSpace(contaDto.NumeroConta))
                throw new Exception("O número da conta é obrigatório.");
            if (string.IsNullOrWhiteSpace(contaDto.TipoConta))
                throw new Exception("O tipo da conta é obrigatório.");
            if (contaDto.Saldo < 0)
                throw new Exception("O saldo não pode ser negativo.");

            // Atualiza somente os campos permitidos
            existingConta.NumeroConta = contaDto.NumeroConta;
            existingConta.TipoConta = contaDto.TipoConta;
            existingConta.Saldo = contaDto.Saldo;

            await _repository.UpdateContaAsync(existingConta);

            return new ContaDto
            {
                ContaId = existingConta.ContaId,
                NumeroConta = existingConta.NumeroConta,
                TipoConta = existingConta.TipoConta,
                Saldo = existingConta.Saldo,
            };
        }


        public async Task<List<Conta>> GetContaPorCliente(int clienteId)
        {
            return await _repository.GetContaPorCliente(clienteId);
        }


        public async Task<bool> DeleteContaAsync(int id)
        {
            return await _repository.DeletarAsync(id);
        }

    }
}
