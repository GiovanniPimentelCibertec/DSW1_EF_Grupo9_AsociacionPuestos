using AsociacionPuestos.Protos;
using AsociacionPuestos.Repositorios;
using Grpc.Core;

namespace AsociacionPuestos.Services
{
    public class ConsultaPuestoService : ConsultaPuesto.ConsultaPuestoBase
    {
        private readonly IPuestoRepositorio _puestos;
        private readonly IDeudaRepositorio _deudas;

        public ConsultaPuestoService(IPuestoRepositorio puestos, IDeudaRepositorio deudas)
        {
            _puestos = puestos;
            _deudas = deudas;
        }

        public override Task<EstadoCuentaReply> ObtenerEstadoCuenta(PuestoRequest request, ServerCallContext context)
        {
            var codigo = request.Codigo.Trim().ToUpper();
            var puesto = _puestos.Listar(codigo).FirstOrDefault(p => p.Codigo == codigo);
            if (puesto == null)
            {
                return Task.FromResult(new EstadoCuentaReply { Encontrado = false, Codigo = codigo });
            }

            var pendientes = _deudas.PendientesPorPuesto(puesto.IdPuesto);
            var respuesta = new EstadoCuentaReply
            {
                Encontrado = true,
                Codigo = puesto.Codigo,
                Propietario = puesto.Propietario,
                Giro = puesto.Giro,
                CantidadPendiente = pendientes.Count,
                TotalPendiente = (double)pendientes.Sum(d => d.Importe)
            };
            foreach (var d in pendientes)
            {
                respuesta.Items.Add(new ItemDeuda
                {
                    IdDeuda = d.IdDeuda,
                    Concepto = d.Concepto,
                    Periodo = d.Periodo,
                    Importe = (double)d.Importe
                });
            }
            return Task.FromResult(respuesta);
        }
    }
}
