using DietasMVC.Models;
using DietasMVC.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace DietasMVC.Controllers
{
    /// Controlador principal para generar dietas personalizadas.
    public class DietaController : Controller
    {
        private readonly OllamaService _ollama;

        public DietaController(OllamaService ollama)
        {
            _ollama = ollama;
        }

        [HttpGet]
        public IActionResult Generar()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Generar(DietaRequest request)
        {
            string prompt = $"Genera una dieta personalizada para una persona de {request.PesoKg} kg cuyo objetivo es {request.Objetivo}. " +
                 $"Devuelve una lista de alimentos con sus cantidades en gramos para cada comida. " +
                 $"Solo texto claro con los alimentos y sus cantidades." +
                 $"Debes tener en cuenta los gramos necesarios de proteina y calorias" +
                 $"Toma en cuenta que la persona hace actividad fisica 5 veces por semana, al final haz un resumen con todos los nutrientes y calorias declarados en la dieta ";


            var respuesta = await _ollama.GenerarAsync(prompt);

            // Devuelve JSON para que el frontend lo maneje sin recargar la página
            return Json(new { html = respuesta });
        }
    }
}


