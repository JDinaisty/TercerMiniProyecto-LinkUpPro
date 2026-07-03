using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers.FunctControllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ArchivosController : ControllerBase
    {
        private readonly IAlmacenamientoService _almacenamientoService;

        public ArchivosController(IAlmacenamientoService almacenamientoService)
        {
            _almacenamientoService = almacenamientoService;
        }

        [HttpPost("subir")]
        public async Task<IActionResult> SubirArchivo([FromForm] IFormFile archivo, [FromForm] string username)
        {
            if (archivo == null || archivo.Length == 0)
                return BadRequest("Archivo no válido.");

            if (string.IsNullOrEmpty(username))
                return BadRequest("El nombre de usuario es requerido.");

            try
            {
                string urlResultado = await _almacenamientoService.GuardarArchivoLocalAsync(archivo, username);
                return Ok(new { Url = urlResultado });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
        }
    }

}
