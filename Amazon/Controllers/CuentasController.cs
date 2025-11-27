using Microsoft.AspNetCore.Mvc;
using Amazon.Repositories;
using Amazon.Models;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

public class CuentasController : Controller
{
    private readonly ITblClientesRepository _clienteRepo;

    public CuentasController(ITblClientesRepository clienteRepo)
    {
        _clienteRepo = clienteRepo;
    }

    public IActionResult Login()
    {
        return View("LoginView");
    }

    [HttpPost]
    public async Task<IActionResult> Login(string correo, string contrasenia)
    {
        var usuario = await _clienteRepo.ValidarLogin(correo, contrasenia);
        if (usuario != null)
        {
            HttpContext.Session.SetInt32("IdUsuario", usuario.id_usuario);
            HttpContext.Session.SetString("NombreUsuario", usuario.nombre);
            return RedirectToAction("Index", "Productos");
        }
        ViewBag.Error = "Credenciales incorrectas";
        return View("LoginView");
    }

    public IActionResult Registro()
    {
        return View("RegistroView");
    }

    [HttpPost]
    public async Task<IActionResult> Registro(TblUsuarios usuario)
    {
        await _clienteRepo.RegistrarUsuario(usuario);
        return RedirectToAction("Login");
    }

    public async Task<IActionResult> Perfil()
    {
        int? id = HttpContext.Session.GetInt32("IdUsuario");
        if (id == null) return RedirectToAction("Login");

        var perfil = await _clienteRepo.ObtenerPerfil(id.Value);
        return View("PerfilView", perfil);
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Productos");
    }
}