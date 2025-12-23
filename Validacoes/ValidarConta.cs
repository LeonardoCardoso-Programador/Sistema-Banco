namespace ApiBanco.Validacoes
{
    public class ValidarConta
    {

        public static bool NumeroContaValido(string numeroConta)
        {
            if (string.IsNullOrWhiteSpace(numeroConta)) return false;
            return System.Text.RegularExpressions.Regex.IsMatch(numeroConta, @"^\d{6}$");
        }

        public static bool ValorInicialValido(decimal valorInicial)
        {
            return valorInicial >= 0;
        }



    }
}
