using System;
using System.Text.RegularExpressions; // Necesario para usar Regex

namespace Domain.ValueObjects
{
    public class YouTubeUrl
    {
        public string OriginalUrl { get; private set; }
        public string VideoId { get; private set; }

        // Este valor calculado siempre estará disponible y correcto
        public string EmbedUrl => $"https://www.youtube.com/embed/{VideoId}";

        private YouTubeUrl(string originalUrl, string videoId)
        {
            OriginalUrl = originalUrl;
            VideoId = videoId;
        }

        public static YouTubeUrl Create(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                throw new ArgumentException("La URL de YouTube no puede estar vacía.");

            // Lógica para extraer el ID
            string extractedId = ExtractVideoId(url);

            if (string.IsNullOrEmpty(extractedId))
                throw new ArgumentException("Debe ingresar un enlace válido de YouTube.");

            return new YouTubeUrl(url, extractedId);
        }

        private static string ExtractVideoId(string url)
        {
            // Expresión regular que cubre formatos: watch?v=, youtu.be/, embed/, live/, shorts/
            string patron = @"(?:youtube\.com\/(?:[^\/]+\/.+\/|(?:v|e(?:mbed)?|live|shorts)\/|.*[?&]v=)|youtu\.be\/)([^""&?\/\s]{11})";

            Match match = Regex.Match(url, patron, RegexOptions.IgnoreCase);

            // Si encuentra una coincidencia exitosa, extrae el grupo 1 (el ID de 11 caracteres)
            return match.Success ? match.Groups[1].Value : string.Empty;
        }
    }
}
