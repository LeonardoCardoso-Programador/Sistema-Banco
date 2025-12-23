using System.Text.RegularExpressions;

namespace ApiBanco.Validacoes
{
    public class ValidarCliente
    {
        public static bool EmailValido(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;

            return Regex.IsMatch(email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                RegexOptions.IgnoreCase);
        }

        public static bool TelefoneValido(string telefone)
        {
            if (string.IsNullOrWhiteSpace(telefone)) return false;

            return Regex.IsMatch(telefone, @"^\d{9}$"); // ex: 9 dígitos
        }

        public static bool NifValido(string nif)
        {
            if (string.IsNullOrWhiteSpace(nif)) return false;

            return Regex.IsMatch(nif, @"^\d{9}$"); // ex: 9 dígitos em Portugal
        }


    }
}
