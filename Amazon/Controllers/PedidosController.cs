using Microsoft.AspNetCore.Mvc;
using Amazon.Repositories;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.Linq;

public class PedidosController : Controller
{
    private readonly ITblPedidosRepository _pedidoRepo;

    public PedidosController(ITblPedidosRepository pedidoRepo)
    {
        _pedidoRepo = pedidoRepo;
    }

    public async Task<IActionResult> Historial()
    {
        int? idUsuario = HttpContext.Session.GetInt32("IdUsuario");
        if (idUsuario == null)
        {
            return RedirectToAction("Login", "Cuentas");
        }

        var pedidos = await _pedidoRepo.ObtenerHistorialPedidos(idUsuario.Value);

        return View("HistorialView", pedidos);
    }

    public async Task<IActionResult> DetallesPedidos(int id)
    {
        int? idUsuario = HttpContext.Session.GetInt32("IdUsuario");
        if (idUsuario == null)
        {
            return RedirectToAction("Login", "Cuentas");
        }

        var detalles = await _pedidoRepo.ObtenerDetallesDePedido(id);

        return View("DetallesPedidosView", detalles);
    }
}