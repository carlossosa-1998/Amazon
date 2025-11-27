using Microsoft.AspNetCore.Mvc;
using Amazon.Repositories;
using Amazon.Models;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.Linq;

public class ComprasController : Controller
{
    private readonly ITblPedidosRepository _pedidoRepo;
    private readonly ITblClientesRepository _clienteRepo;

    public ComprasController(ITblPedidosRepository pedidoRepo, ITblClientesRepository clienteRepo)
    {
        _pedidoRepo = pedidoRepo;
        _clienteRepo = clienteRepo;
    }

    public async Task<IActionResult> Shipping()
    {
        int? idUsuario = HttpContext.Session.GetInt32("IdUsuario");
        if (idUsuario == null) return RedirectToAction("Login", "Cuentas");

        var direcciones = await _clienteRepo.ObtenerDirecciones(idUsuario.Value);
        return View("ShippingView", direcciones);
    }

    [HttpPost]
    public IActionResult GuardarEnvio(int idDireccion)
    {
        HttpContext.Session.SetInt32("IdDireccionEnvio", idDireccion);
        return RedirectToAction("Pago");
    }

    public IActionResult Pago()
    {
        return View("PagoView");
    }

    [HttpPost]
    public async Task<IActionResult> ProcesarPago()
    {
        int? idUsuario = HttpContext.Session.GetInt32("IdUsuario");
        int? idDireccion = HttpContext.Session.GetInt32("IdDireccionEnvio");

        if (idUsuario == null || idDireccion == null) return RedirectToAction("Shipping");

        int idCarrito = await _pedidoRepo.ObtenerOCrearCarrito(idUsuario.Value);
        await _pedidoRepo.CrearPedidoDesdeCarrito(idUsuario.Value, idDireccion.Value, idCarrito);

        return RedirectToAction("Confirmacion");
    }

    public IActionResult Confirmacion()
    {
        return View("ConfirmacionView");
    }
}