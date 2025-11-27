using Microsoft.AspNetCore.Mvc;
using Amazon.Repositories;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

public class CarritosController : Controller
{
    private readonly ITblPedidosRepository _pedidoRepo;

    public CarritosController(ITblPedidosRepository pedidoRepo)
    {
        _pedidoRepo = pedidoRepo;
    }

    public async Task<IActionResult> Carritos()
    {
        int? idUsuario = HttpContext.Session.GetInt32("IdUsuario");
        if (idUsuario == null) return RedirectToAction("Login", "Cuentas");

        int idCarrito = await _pedidoRepo.ObtenerOCrearCarrito(idUsuario.Value);
        var detalles = await _pedidoRepo.ObtenerDetallesCarrito(idCarrito);
        return View("CarritosView", detalles);
    }

    [HttpPost]
    public async Task<IActionResult> Agregar(int idVariante, int cantidad)
    {
        int? idUsuario = HttpContext.Session.GetInt32("IdUsuario");
        if (idUsuario == null) return RedirectToAction("Login", "Cuentas");

        int idCarrito = await _pedidoRepo.ObtenerOCrearCarrito(idUsuario.Value);
        await _pedidoRepo.AgregarItemACarrito(idCarrito, idVariante, cantidad);

        return RedirectToAction("Carritos");
    }
}