using ApiBanco.Models;
using ApiBanco.Repository.ContaRepository;
using ApiBanco.Repository.TransacaoRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApiBanco.Services.TransacaoService
{
    public class TransacaoServices : ITransacaoService
    {
        private readonly ITransacaoRepositorycs _repository;

        private readonly IContaRepository _contaRepository;

        public TransacaoServices(ITransacaoRepositorycs repository, IContaRepository contaRepository)
        {
            _repository = repository;
            _contaRepository = contaRepository;
        }

     

        // Listar todas as transações
        public async Task<List<TransacaoDto>> GetTrans()
        {
            var transacoes = await _repository.GetAsync();
            return transacoes.Select(t => new TransacaoDto
            {
                TransacaoId = t.TransacaoId,
                Valor = t.Valor,
                Tipo = t.Tipo,
                Data = t.Data,
                ContaId = t.ContaId
            }).ToList();
        }

        // Obter transação pelo ID
        public async Task<TransacaoDto?> GetByIdTrans(int id)
        {
            var t = await _repository.GetByIdAsync(id);
            if (t == null) return null;

            return new TransacaoDto
            {
                TransacaoId = t.TransacaoId,
                Valor = t.Valor,
                Tipo = t.Tipo,
                Data = t.Data,
                ContaId = t.ContaId
            };
        }

        public async Task<TransacaoDto> CreateTrans(TransacaoDto dto)
        {
            // Validações básicas
            if (dto.Valor <= 0)
                throw new Exception("O valor deve ser maior que zero.");

            if (string.IsNullOrWhiteSpace(dto.Tipo))
                throw new Exception("O tipo da transação é obrigatório.");

            if (dto.ContaId <= 0)
                throw new Exception("Conta de origem inválida.");

            // Busca a conta de origem
            var contaOrigem = await _contaRepository.GetByIdAsync(dto.ContaId);
            if (contaOrigem == null)
                throw new Exception("Conta de origem não encontrada.");

            // Transferência: verifica conta destino
            Conta contaDestino = null;
            if (dto.Tipo.ToUpper() == "TRANSFERENCIA")
            {
                if (!dto.ContaDestinoId.HasValue || dto.ContaDestinoId <= 0)
                    throw new Exception("Conta de destino inválida.");

                contaDestino = await _contaRepository.GetByIdAsync(dto.ContaDestinoId.Value);
                if (contaDestino == null)
                    throw new Exception("Conta de destino não encontrada.");
            }

            // Verifica saldo suficiente
            if ((dto.Tipo.ToUpper() == "SAQUE" || dto.Tipo.ToUpper() == "TRANSFERENCIA") && contaOrigem.Saldo < dto.Valor)
                throw new Exception("Saldo insuficiente.");

            // Atualiza saldo da conta de origem
            if (dto.Tipo.ToUpper() == "DEPOSITO")
                contaOrigem.Saldo += dto.Valor;
            else if (dto.Tipo.ToUpper() == "SAQUE" || dto.Tipo.ToUpper() == "TRANSFERENCIA")
                contaOrigem.Saldo -= dto.Valor;

            await _contaRepository.UpdateContaAsync(contaOrigem);

            // Se for transferência, credita na conta de destino
            if (dto.Tipo.ToUpper() == "TRANSFERENCIA")
            {
                contaDestino.Saldo += dto.Valor;
                await _contaRepository.UpdateContaAsync(contaDestino);
            }

            // Criação da transação de origem
            var transacaoOrigem = new Transacao
            {
                Valor = dto.Valor,
                Tipo = dto.Tipo.ToUpper(),
                ContaId = contaOrigem.ContaId,
                ContaDestinoId = dto.Tipo.ToUpper() == "TRANSFERENCIA" ? dto.ContaDestinoId : null,
                Data = DateTime.UtcNow
            };

            var criada = await _repository.CreateAsync(transacaoOrigem);

            // Se transferência, criar transação de entrada na conta de destino (opcional)
            if (dto.Tipo.ToUpper() == "TRANSFERENCIA")
            {
                var transacaoDestino = new Transacao
                {
                    Valor = dto.Valor,
                    Tipo = "DEPOSITO",
                    ContaId = contaDestino.ContaId,
                    Data = DateTime.UtcNow
                };
                await _repository.CreateAsync(transacaoDestino);
            }

            // Retorna DTO para o front
            return new TransacaoDto
            {
                TransacaoId = criada.TransacaoId,
                Valor = criada.Valor,
                Tipo = criada.Tipo,
                Data = criada.Data,
                ContaId = criada.ContaId,
                ContaDestinoId = criada.ContaDestinoId
            };
        }

        public async Task<List<TransacaoDto>> GetTransferenciasPorContaAsync(int contaId)
        {
            if (contaId <= 0)
                throw new Exception("Conta inválida.");

            var transferencias = await _repository.GetTransferenciasPorContaAsync(contaId);

            return transferencias.Select(t => new TransacaoDto
            {
                TransacaoId = t.TransacaoId,
                Valor = t.Valor,
                Tipo = t.Tipo,
                Data = t.Data,
                ContaId = t.ContaId
            }).ToList();
        }

        public async Task<List<Transacao>> GetExtratoPorConta(int contaId)
        {
            return await _repository.GetTransferenciasPorContaAsync(contaId);
        }



        // Deletar transação
        public async Task<bool> DeleteTrans(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
