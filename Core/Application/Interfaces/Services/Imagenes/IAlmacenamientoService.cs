using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Services
{
    public interface IAlmacenamientoService
    {
        Task<string> GuardarArchivoLocalAsync(IFormFile archivo, string username);
    }
}
