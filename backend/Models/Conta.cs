using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ApiBanco.Models
{
        public class Conta
        {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // <- aqui
        public int ContaId { get; set; }
            public string NumeroConta { get; set; }
        public string TipoConta { get; set; }
        public decimal Saldo { get; set; }

            // FK
            public int ClienteId { get; set; }

        [JsonIgnore] // <- impede loop infinito

        public Cliente Cliente { get; set; }

            public List<Transacao> Transacoes { get; set; }
        }

    public class ContaDto
    {
        public int ContaId { get; set; }           // necessário para atualização
        public string NumeroConta { get; set; }
        public string TipoConta { get; set; }
        public decimal Saldo { get; set; }

    }

    public class ContaCreateDto
    {
        public int ContaId { get; set; }           // necessário para atualização
        public string NumeroConta { get; set; }
        public string TipoConta { get; set; }
        public decimal Saldo { get; set; }
        public int ClienteId { get; set; } // obrigatório na criação
    }

}
