using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace AsociacionPuestos.Hubs
{
    // Los avisos se mandan desde PagoController y DeudaController con IHubContext
    [Authorize]
    public class NotificacionHub : Hub
    {
    }
}
