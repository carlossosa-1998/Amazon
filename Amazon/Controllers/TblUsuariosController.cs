using Microsoft.AspNetCore.Mvc;
using Amazon.Repositories;
using System.Threading.Tasks;

namespace Amazon.Controllers
{
    public class TblUsuariosController : Controller
    {
        private readonly ITblUsuariosRepository _usuariosRepository;

        public TblUsuariosController(ITblUsuariosRepository usuariosRepository)
        {
            _usuariosRepository = usuariosRepository;
        }
        public async Task<IActionResult> Index()
        {
            var usuarios = await _usuariosRepository.ObtenerUsuarios();

            return View("TblUsuariosView", usuarios);
        }

        public async Task<IActionResult> Detalles(int id)
        {
            var usuario = await _usuariosRepository.ObtenerUsuario(id);
            if (usuario == null)
            {
                return NotFound();
            }

            return View("~/Views/Home/TblUsuariosDetallesView.cshtml", usuario);
        }
    }
}