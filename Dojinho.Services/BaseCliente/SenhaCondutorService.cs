using Dojinho.Data.Interfaces.BaseCliente;
using Dojinho.Domain.BaseCliente;
using Dojinho.Domain.Constants;
using Dojinho.Domain.FitcarAutorizador;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Dojinho.Services.BaseCliente
{
    public class SenhaCondutorService
    {
        private readonly ICondutorRepository _condutorRepository;

        public SenhaCondutorService(ICondutorRepository condutorRepository)
        {
            _condutorRepository = condutorRepository;
        }

        public ERetorno VerificarOuCadastrar(Condutor condutor, string senha, string bancoCliente)
        {
            if (!string.IsNullOrEmpty(condutor.Senha) || string.IsNullOrEmpty(senha))
                return ERetorno.SenhaIncorreta;

            if (senha.Length < 2)
                return ERetorno.SenhaMinimo2Digitos;

            _condutorRepository.CadastrarSenha(condutor, senha, bancoCliente);
            return ERetorno.EmProcesso;
        }

        public static bool Validar(Condutor condutor, string senha)
        {
            return CompararHash(condutor.Senha, senha);
        }

        public static bool ValidarEntradaManual(string senha, string descricaoEntrada)
        {
            return senha == Senha.SenhaCondutor && descricaoEntrada == DescricaoEntrada.Manual;
        }

        public static bool CompararHash(string valor, string valorComparado)
        {
            if (string.IsNullOrEmpty(valor) || string.IsNullOrEmpty(valorComparado))
                return false;

            var hashValor = VerificarHash(valor) ? valor : ObterMD5Hash(valor);
            var hashComparado = VerificarHash(valorComparado) ? valorComparado : ObterMD5Hash(valorComparado);

            return string.Equals(hashValor, hashComparado, StringComparison.OrdinalIgnoreCase);
        }

        public static string ObterMD5Hash(string valor)
        {
            // step 1, calculate MD5 hash from input
            MD5 md5 = System.Security.Cryptography.MD5.Create();
            byte[] inputBytes = System.Text.Encoding.ASCII.GetBytes(valor);
            byte[] hash = md5.ComputeHash(inputBytes);

            // step 2, convert byte array to hex string
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < hash.Length; i++)
            {
                sb.Append(hash[i].ToString("X2"));
            }
            return sb.ToString();
        }

        public static bool VerificarHash(string valor)
        {
            Regex regex = new Regex("[0-9a-fA-F]{32}");

            if (regex.IsMatch(valor))
                return true;
            else
                return false;
        }
    }
}
