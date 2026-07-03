using Application.Interfaces.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Services
{
    public class AlmacenamientoLocalService : IAlmacenamientoService
    {
        private readonly IWebHostEnvironment _env;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AlmacenamientoLocalService(IWebHostEnvironment env, IHttpContextAccessor httpContextAccessor)
        {
            _env = env;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<string> GuardarArchivoLocalAsync(IFormFile archivo, string username)
        {
            // 1. Definir la carpeta de destino (wwwroot/uploads)
            string carpetaUploads = Path.Combine(_env.WebRootPath, "uploads");
            if (!Directory.Exists(carpetaUploads))
            {
                Directory.CreateDirectory(carpetaUploads);
            }

            // 2. Generar el nombre único: username_codigo.extension
            string codigoUnico = Guid.NewGuid().ToString("N").Substring(0, 8); // Código corto de 8 caracteres
            string extension = Path.GetExtension(archivo.FileName);
            string nombreArchivo = $"{username}_{codigoUnico}{extension}";

            // 3. Ruta física completa en el servidor
            string rutaCompleta = Path.Combine(carpetaUploads, nombreArchivo);

            // 4. Guardar el archivo en el disco
            using (var stream = new FileStream(rutaCompleta, FileMode.Create))
            {
                await archivo.CopyToAsync(stream);
            }

            // 5. Construir y devolver la URL pública (ej: https://localhost:7123/uploads/user_1234.jpg)
            var request = _httpContextAccessor.HttpContext.Request;
            string urlBase = $"{request.Scheme}://{request.Host}";
            string urlCompleta = $"{urlBase}/uploads/{nombreArchivo}";

            return urlCompleta;
        }
    }
}
