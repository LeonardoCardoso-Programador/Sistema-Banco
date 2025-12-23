using static System.Net.Mime.MediaTypeNames;

namespace ApiBanco.Models
{
    public class Cliente
    {

        public int ClienteId { get; set; }
        public string Nome { get; set; }
        public string Nif { get; set; }
        public string Telefone { get; set; }
        public string Email { get; set; }
        public List<Conta> Contas { get; set; }

    }

    public class ClienteDto
    {
        public int ClienteId { get; set; } // só necessário para atualização
        public string Nome { get; set; }
        public string Nif { get; set; }
        public string Telefone { get; set; }
        public string Email { get; set; }
    }
}
