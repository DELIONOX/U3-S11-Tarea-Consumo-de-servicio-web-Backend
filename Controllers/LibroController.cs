using Microsoft.AspNetCore.Mvc;
using LibreriaBackend.Models;
using LibreriaBackend.Services;

namespace LibreriaBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LibroController : ControllerBase
    {
        private readonly LibroService _libroService;

        public LibroController(LibroService libroService)
        {
            _libroService = libroService;
        }

        [HttpGet]
        public ActionResult<List<Libro>> ObtenerLibros()
        {
            var libros = _libroService.ObtenerLibros();
            return Ok(libros);
        }
    }
}