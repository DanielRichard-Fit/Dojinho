using Dojinho.Domain.FitcarAutorizador;

namespace Dojinho.Domain.BaseCliente
{
    public class ValidarCondutorRequisicao
    {
        public Condutor? Condutor { get; set; }
        public string Senha { get; set; } = string.Empty;
        public string BancoCliente { get; set; } = string.Empty;
        public string DescricaoEntrada { get; set; } = string.Empty;
        public int CodigoCliente { get; set; }
        public Veiculo Veiculo { get; set; } = new();
        public Requisicao Requisicao { get; set; } = new();
    }
}
