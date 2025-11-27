using Microsoft.AspNetCore.Mvc;
using Amazon.Repositories;
using System.Threading.Tasks;

public class AdminController : Controller
{
    private readonly ITblAdminRepository _adminRepo;
    private readonly ITblProductosRepository _productoRepo;
    private readonly ITblPedidosRepository _pedidoRepo;

    public AdminController(ITblAdminRepository adminRepo, ITblProductosRepository productoRepo, ITblPedidosRepository pedidoRepo)
    {
        _adminRepo = adminRepo;
        _productoRepo = productoRepo;
        _pedidoRepo = pedidoRepo;
    }

    public async Task<IActionResult> Resumen()
    {
        var stats = await _adminRepo.ObtenerResumenVentas();
        return View("ResumenView", stats);
    }

    public async Task<IActionResult> ControlProductos()
    {
        var productos = await _productoRepo.ObtenerListaProductos();
        return View("ControlProductosView", productos);
    }

    [HttpPost]
    public async Task<IActionResult> EliminarProducto(int id)
    {
        await _productoRepo.EliminarProducto(id);
        return RedirectToAction("ControlProductos");
    }

    public async Task<IActionResult> Inventarios()
    {
        var inventario = await _adminRepo.ObtenerInventarioCompleto();
        return View("InventariosView", inventario);
    }

    public async Task<IActionResult> Pedidos()
    {
        var pedidos = await _pedidoRepo.ObtenerTodosLosPedidos();
        return View("PedidosView", pedidos);
    }
}