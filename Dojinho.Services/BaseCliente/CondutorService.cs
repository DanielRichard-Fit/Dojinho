using Dojinho.Data.Interfaces.BaseCliente;
using Dojinho.Domain;
using Dojinho.Domain.BaseCliente;
using Dojinho.Domain.FitcarAutorizador;
using Dojinho.Services.Interfaces.BaseCliente;
using Dojinho.Services.Interfaces.Icode;
using System.Diagnostics.CodeAnalysis;

namespace Dojinho.Services.BaseCliente
{
    public class CondutorService : ICondutorService
    {
        private readonly IPermissaoXClienteService _permissaoXClienteService;
        private readonly SenhaCondutorService _senhaService;
        private readonly CnhCondutorService _cnhService;
        private readonly IntervaloCondutorService _intervaloService;

        public CondutorService(ICondutorRepository condutorRepository,
                               IPermissaoXClienteService permissaoXClienteService,
                               IVeiculoService veiculoService)
        {
            _permissaoXClienteService = permissaoXClienteService;
            _senhaService = new SenhaCondutorService(condutorRepository);
            _cnhService = new CnhCondutorService();
            _intervaloService = new IntervaloCondutorService(veiculoService);
        }

        public ERetorno ValidarCondutor(ValidarCondutorRequisicao requisicao)
        {
            var permissaoMenuRestricao = _permissaoXClienteService.ObterPermissao(requisicao.CodigoCliente, Permissao.MenuRestricao);
            var condutor = requisicao.Condutor;

            if (!ValidarCondutorExiste(condutor))
                return ERetorno.CondutorNaoLocalizado;

            if (!condutor.status)
                return ERetorno.CondutorBloqueado;

            var resultadoValidacoes = SenhaCondutorService.ValidarEntradaManual(requisicao.Senha, requisicao.DescricaoEntrada)
                ? null
                : ValidarSenhaEIntervalo(requisicao, condutor);

            if (resultadoValidacoes.HasValue)
                return resultadoValidacoes.Value;

            return _cnhService.Verificar(condutor, permissaoMenuRestricao);
        }

        private ERetorno? ValidarSenhaEIntervalo(ValidarCondutorRequisicao requisicao, Condutor condutor)
        {
            if (string.IsNullOrEmpty(condutor.Senha))
                return _senhaService.VerificarOuCadastrar(condutor, requisicao.Senha, requisicao.BancoCliente);

            if (!SenhaCondutorService.Validar(condutor, requisicao.Senha))
                return ERetorno.SenhaIncorreta;

            return _intervaloService.Validar(condutor, requisicao.Veiculo, requisicao.BancoCliente);
        }

        public bool ValidarCondutorExiste([NotNullWhen(true)] Condutor? condutor)
        {
            return condutor != null;
        }
    }
}
