using Newtonsoft.Json;

namespace SWAPIAutomation.Models
{
    public class Planet
    {
        [JsonProperty("name")]
        public string Name { get; set; } = string.Empty;

        [JsonProperty("rotation_period")]
        public string RotationPeriod { get; set; } = string.Empty;

        [JsonProperty("orbital_period")]
        public string OrbitalPeriod { get; set; } = string.Empty;

        [JsonProperty("diameter")]
        public string Diameter { get; set; } = string.Empty;

        [JsonProperty("climate")]
        public string Climate { get; set; } = string.Empty;

        [JsonProperty("gravity")]
        public string Gravity { get; set; } = string.Empty;

        [JsonProperty("terrain")]
        public string Terrain { get; set; } = string.Empty;

        [JsonProperty("surface_water")]
        public string SurfaceWater { get; set; } = string.Empty;

        [JsonProperty("population")]
        public string Population { get; set; } = string.Empty;

        [JsonProperty("residents")]
        public List<string> Residents { get; set; } = new List<string>();

        [JsonProperty("films")]
        public List<string> Films { get; set; } = new List<string>();

        [JsonProperty("created")]
        public DateTime Created { get; set; }

        [JsonProperty("edited")]
        public DateTime Edited { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; } = string.Empty;

        public DateTime DateImported { get; set; } = DateTime.Now;
    }
}