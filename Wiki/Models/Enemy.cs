using System.Text.Json.Serialization;
using System.Collections.Generic;

namespace Wiki.Models
{
    public class Enemy
    {
        public int Id { get; set; }

        [JsonPropertyName("nombre")]
        public string Name { get; set; }

        [JsonPropertyName("descripcion")]
        public string Description { get; set; }

        [JsonPropertyName("imagenPath")]
        public string ImagePath { get; set; }

        public List<HabilidadEnemigo> Abilities { get; set; } = new List<HabilidadEnemigo>();
    }
}