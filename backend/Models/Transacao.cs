using System.Text.Json.Serialization;

namespace ApiBanco.Models
{
    public class Transacao
    {
        public int TransacaoId { get; set; }

        public int ContaId { get; set; }              // Conta de origem
        public Conta Conta { get; set; }              // Relacionamento com Conta

        public int? ContaDestinoId { get; set; }      // Conta de destino (opcional)
        public Conta ContaDestino { get; set; }       // Relacionamento com Conta destino

        public decimal Valor { get; set; }            // Valor da transação
        public string Tipo { get; set; }              // "Deposito", "Saque", "Transferencia"
        public DateTime Data { get; set; }            // Data da transação
    }


    public class TransacaoDto
    {
        public int TransacaoId { get; set; }
        public decimal Valor { get; set; }
        public string Tipo { get; set; }
        public DateTime Data { get; set; }
        public int ContaId { get; set; }
        public int? ContaDestinoId { get; set; }  // Adicionado para transferências
    }


}
