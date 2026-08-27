using Dojinho.Domain.BaseCliente;
using Dojinho.Domain.FitcarAutorizador;
using Dojinho.Services.Interfaces.BaseCliente;

namespace Dojinho.Services.BaseCliente
{
    public class IntervaloCondutorService
    {
        private readonly IVeiculoService _veiculoService;

        public IntervaloCondutorService(IVeiculoService veiculoService)
        {
            _veiculoService = veiculoService;
        }

        public ERetorno? Validar(Condutor condutor, Veiculo veiculo, string bancoCliente)
        {
            if (!IntervaloAindaNaoAtingido(condutor))
                return null;

            if (!_veiculoService.ValidarVeiculoAbastecimento(veiculo))
                return ERetorno.TempoIntervaloCondutorExcedido;

            if (veiculo.tipocomb_veiculo == 4)
                return null;

            _veiculoService.AtualizarFlagLiberaVeiculo(veiculo, bancoCliente);
            return null;
        }

        private static bool IntervaloAindaNaoAtingido(Condutor condutor)
        {
            return condutor.IntervaloAbastecimento != 0
                && condutor.UltimoAbastecimento != -1
                && condutor.UltimoAbastecimento < condutor.IntervaloAbastecimento;
        }
    }
}
