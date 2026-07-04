using Microsoft.AspNetCore.Http;

namespace Application.Interfaces.Services
{
    public interface IAlmacenamientoService
    {
        Task<string> GuardarArchivoLocalAsync(IFormFile archivo, string username);
    }
}
