using Microsoft.AspNetCore.Mvc;
using Amazon.Repositories;
using System.Threading.Tasks;

public class ProductosController : Controller
{
    private readonly ITblProductosRepository _productoRepo;

    public ProductosController(ITblProductosRepository productoRepo)
    {
        _productoRepo = productoRepo;
    }

    public async Task<IActionResult> Index(string busqueda)
    {
        var productos = await _productoRepo.ObtenerListaProductos(busqueda);

        return View("Index", productos);
    }

    public async Task<IActionResult> Detalles(int id)
    {
        var producto = await _productoRepo.ObtenerDetallesProducto(id);

        if (producto == null)
        {
            return NotFound();
        }

        return View("DetallesView", producto);
    }
}