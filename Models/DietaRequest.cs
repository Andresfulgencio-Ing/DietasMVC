namespace DietasMVC.Models
{
    /// Modelo que representa los datos ingresados por el usuario
    /// para generar una dieta personalizada.
    public class DietaRequest
    {
        public int PesoKg { get; set; }
        public string Objetivo { get; set; }
    }
}
