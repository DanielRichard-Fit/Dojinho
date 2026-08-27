using Dojinho.Domain.BaseCliente;
using Dojinho.Domain.FitcarAutorizador;

namespace Dojinho.Services.Interfaces.BaseCliente
{
    public interface ICondutorService
    {
        ERetorno ValidarCondutor(ValidarCondutorRequisicao dados);
    }
}
