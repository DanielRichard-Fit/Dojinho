using Dojinho.Domain.BaseCliente;
using Dojinho.Domain.FitcarAutorizador;
using Dojinho.Domain.Icode;

namespace Dojinho.Services.BaseCliente
{
    public class CnhCondutorService
    {
        public ERetorno Verificar(Condutor condutor, PermissaoXCliente permissao)
        {
            if (permissao != null && condutor.ValidadeCNH.AddDays(condutor.ToleranciaCnhVencida) >= DateTime.Today)
                return ERetorno.EmProcesso;

            return condutor.tipoRestricaoValidadeCnh
                ? ERetorno.CNHVencida
                : ERetorno.EmProcesso;
        }
    }
}
