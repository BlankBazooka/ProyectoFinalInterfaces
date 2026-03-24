using Newtonsoft.Json;

namespace Wiki.Models
{
    public class Habilidades
    {
        [JsonProperty("nombre")]
        public string Nombre { get; set; }

        [JsonProperty("descripcion")]
        public string Descripcion { get; set; }

        [JsonProperty("iconoPath")]
        public string IconoPath { get; set; }

        [JsonProperty("desbloqueada")]
        public bool IsUnlocked { get; set; }
    }
}