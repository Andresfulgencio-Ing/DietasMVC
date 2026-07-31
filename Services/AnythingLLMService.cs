using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DietasMVC.Services
{
    /// Servicio que se conecta con Ollama para generar dietas
    /// usando modelos de lenguaje instalados localmente.
    public class OllamaService
    {
        private readonly HttpClient _httpClient;

        public OllamaService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("http://localhost:11434/");
        }

        /// Envía un prompt a Ollama y devuelve la respuesta generada.
        public async Task<string> GenerarAsync(string prompt)
        {
            var requestBody = new
            {
                model = "llama3.2:1b", // modelo instalado
                prompt = prompt,
                stream = false
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("api/generate", content);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(result);
            var texto = doc.RootElement.GetProperty("response").GetString();

            return texto ?? "No se generó respuesta.";
        }
    }
}
