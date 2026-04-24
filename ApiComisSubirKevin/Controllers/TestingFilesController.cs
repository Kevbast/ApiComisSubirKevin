using ApiComisSubirKevin.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiComisSubirKevin.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestingFilesController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;

        public TestingFilesController(IWebHostEnvironment env)
        {
            _env = env;
        }

        // ==========================================
        // 1. POST: /api/TestingFiles
        // Recibe Base64 desde Angular y lo guarda
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> testingfiles([FromBody] FileModel model)
        {
            if (string.IsNullOrWhiteSpace(model.filename) || string.IsNullOrWhiteSpace(model.filecontent))
            {
                return BadRequest("El nombre del archivo y el contenido son obligatorios.");
            }

            try
            {
                // 1. Limpiar el Base64 por si Angular envía la cabecera "data:image/jpeg;base64,..."
                string base64Data = model.filecontent;
                if (base64Data.Contains(","))
                {
                    base64Data = base64Data.Split(',')[1];
                }

                // 2. Convertir texto a bytes
                byte[] fileBytes = Convert.FromBase64String(base64Data);

                // 3. Preparar la ruta (wwwroot/images/testing)
                string webRootPath = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                string folderPath = Path.Combine(webRootPath, "images", "testing");

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                // 4. Guardar archivo físicamente
                string filePath = Path.Combine(folderPath, model.filename);
                await System.IO.File.WriteAllBytesAsync(filePath, fileBytes);

                return Ok(new { mensaje = $"Archivo {model.filename} subido correctamente." });
            }
            catch (FormatException)
            {
                return BadRequest("El contenido proporcionado no es una cadena Base64 válida.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno al procesar el archivo: {ex.Message}");
            }
        }

        // ==========================================
        // 2. GET: /api/TestingFiles/Images
        // Devuelve la lista de imágenes con sus URLs
        // ==========================================
        [HttpGet("Images")]
        public IActionResult personajes()
        {
            try
            {
                // 1. Definir la ruta física a leer
                string webRootPath = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                string folderPath = Path.Combine(webRootPath, "images", "testing");

                // Lista que devolveremos
                List<Models.FileInfo> listaArchivos = new List<Models.FileInfo>();

                // Si la carpeta no existe, devolvemos la lista vacía inmediatamente
                if (!Directory.Exists(folderPath))
                {
                    return Ok(listaArchivos);
                }

                // 2. Leer archivos del disco duro
                string[] files = Directory.GetFiles(folderPath);

                // 3. Obtener la base de la URL (Ej: https://localhost:7123)
                var baseUrl = $"{Request.Scheme}://{Request.Host}{Request.PathBase}";

                // 4. Mapear cada archivo físico a tu modelo FileInfo
                foreach (string filePath in files)
                {
                    string fileName = Path.GetFileName(filePath);

                    listaArchivos.Add(new Models.FileInfo
                    {
                        filename = fileName,
                        urlPath = $"{baseUrl}/images/testing/{fileName}"
                    });
                }

                return Ok(listaArchivos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al recuperar las imágenes: {ex.Message}");
            }
        }
    }
}
