using Newtonsoft.Json;

namespace Wiki.Models
{
    public class HabilidadEnemigo
    {
        [JsonProperty("nombre")]
        public string Nombre { get; set; }

        [JsonProperty("descripcionDetallada")]
        public string DescripcionDetallada { get; set; }
    }
}
