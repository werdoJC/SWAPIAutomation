using SWAPIAutomation.Models;

namespace SWAPIAutomation.Services
{
    public class DocumentService
    {
        private readonly string _outputDirectory;

        public DocumentService(string? outputDirectory = null)
        {
            _outputDirectory = outputDirectory ?? Environment.CurrentDirectory;
            
            // Ensure output directory exists
            if (!Directory.Exists(_outputDirectory))
            {
                Directory.CreateDirectory(_outputDirectory);
            }
        }

        /// <summary>
        /// Creates a user-friendly text document summarizing planet information
        /// </summary>
        /// <param name="planet">Planet data to document</param>
        /// <returns>Full path to the created document</returns>
        /// <exception cref="ArgumentNullException">Thrown when planet is null</exception>
        /// <exception cref="IOException">Thrown when file operations fail</exception>
        public async Task<string> CreatePlanetSummaryAsync(Planet planet)
        {
            if (planet == null)
                throw new ArgumentNullException(nameof(planet));

            var fileName = $"{planet.Name}_Summary_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
            var fullPath = Path.Combine(_outputDirectory, fileName);

            try
            {
                var content = GeneratePlanetSummaryContent(planet);
                
                await File.WriteAllTextAsync(fullPath, content);
                
                Console.WriteLine($"Planet summary document created: {fullPath}");
                return fullPath;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating planet summary document: {ex.Message}");
                throw new IOException("Failed to create planet summary document", ex);
            }
        }

        /// <summary>
        /// Generates the formatted content for the planet summary
        /// </summary>
        /// <param name="planet">Planet data to format</param>
        /// <returns>Formatted text content</returns>
        private static string GeneratePlanetSummaryContent(Planet planet)
        {
            var content = new System.Text.StringBuilder();
            
            content.AppendLine("=" + new string('=', 60));
            content.AppendLine($"   STAR WARS PLANET SUMMARY: {planet.Name.ToUpper()}");
            content.AppendLine("=" + new string('=', 60));
            content.AppendLine();
            
            content.AppendLine("BASIC INFORMATION:");
            content.AppendLine("-" + new string('-', 40));
            content.AppendLine($"Planet Name:          {planet.Name}");
            content.AppendLine($"Climate:              {planet.Climate}");
            content.AppendLine($"Terrain:              {planet.Terrain}");
            content.AppendLine($"Population:           {FormatPopulation(planet.Population)}");
            content.AppendLine();
            
            content.AppendLine("PHYSICAL CHARACTERISTICS:");
            content.AppendLine("-" + new string('-', 40));
            content.AppendLine($"Diameter:             {FormatDiameter(planet.Diameter)}");
            content.AppendLine($"Gravity:              {planet.Gravity}");
            content.AppendLine($"Surface Water:        {FormatSurfaceWater(planet.SurfaceWater)}");
            content.AppendLine();
            
            content.AppendLine("ORBITAL MECHANICS:");
            content.AppendLine("-" + new string('-', 40));
            content.AppendLine($"Rotation Period:      {FormatTimePeriod(planet.RotationPeriod, "hours")}");
            content.AppendLine($"Orbital Period:       {FormatTimePeriod(planet.OrbitalPeriod, "days")}");
            content.AppendLine();
            
            content.AppendLine("STAR WARS UNIVERSE CONNECTIONS:");
            content.AppendLine("-" + new string('-', 40));
            content.AppendLine($"Notable Residents:    {FormatCount(planet.Residents?.Count)} character(s)");
            content.AppendLine($"Featured in Films:    {FormatCount(planet.Films?.Count)} movie(s)");
            content.AppendLine();
            
            if (planet.Residents?.Any() == true)
            {
                content.AppendLine("RESIDENT CHARACTERS:");
                content.AppendLine("-" + new string('-', 40));
                for (int i = 0; i < planet.Residents.Count; i++)
                {
                    var residentId = ExtractIdFromUrl(planet.Residents[i]);
                    content.AppendLine($"  {i + 1}. Character ID: {residentId}");
                }
                content.AppendLine();
            }
            
            if (planet.Films?.Any() == true)
            {
                content.AppendLine("MOVIE APPEARANCES:");
                content.AppendLine("-" + new string('-', 40));
                for (int i = 0; i < planet.Films.Count; i++)
                {
                    var filmId = ExtractIdFromUrl(planet.Films[i]);
                    var episodeInfo = GetEpisodeInfo(filmId);
                    content.AppendLine($"  {i + 1}. {episodeInfo}");
                }
                content.AppendLine();
            }
            
            content.AppendLine("DATA SOURCE INFORMATION:");
            content.AppendLine("-" + new string('-', 40));
            content.AppendLine($"Source:               Star Wars API (SWAPI)");
            content.AppendLine($"Original URL:         {planet.Url}");
            content.AppendLine($"Data Created:         {FormatDateTime(planet.Created)}");
            content.AppendLine($"Last Updated:         {FormatDateTime(planet.Edited)}");
            content.AppendLine($"Import Date:          {FormatDateTime(planet.DateImported)}");
            content.AppendLine();
            
            content.AppendLine("=" + new string('=', 60));
            content.AppendLine("This document was automatically generated by SWAPI Automation");
            content.AppendLine($"Generated on: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            content.AppendLine("=" + new string('=', 60));
            
            return content.ToString();
        }

        private static string FormatPopulation(string population)
        {
            if (string.IsNullOrWhiteSpace(population) || population == "unknown")
                return "Unknown";
            
            if (long.TryParse(population, out long popValue))
                return popValue.ToString("N0") + " inhabitants";
            
            return population;
        }

        private static string FormatDiameter(string diameter)
        {
            if (string.IsNullOrWhiteSpace(diameter) || diameter == "unknown")
                return "Unknown";
            
            if (long.TryParse(diameter, out long diamValue))
                return diamValue.ToString("N0") + " km";
            
            return diameter;
        }

        private static string FormatSurfaceWater(string surfaceWater)
        {
            if (string.IsNullOrWhiteSpace(surfaceWater) || surfaceWater == "unknown")
                return "Unknown";
            
            return surfaceWater + "%";
        }

        private static string FormatTimePeriod(string period, string unit)
        {
            if (string.IsNullOrWhiteSpace(period) || period == "unknown")
                return "Unknown";
            
            return $"{period} {unit}";
        }

        private static string FormatCount(int? count)
        {
            return count?.ToString() ?? "0";
        }

        private static string FormatDateTime(DateTime dateTime)
        {
            if (dateTime == default)
                return "Unknown";
            
            return dateTime.ToString("yyyy-MM-dd HH:mm:ss");
        }

        private static string ExtractIdFromUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return "Unknown";
            
            // Extract ID from SWAPI URL format: https://swapi.info/api/people/1/
            var segments = url.TrimEnd('/').Split('/');
            return segments.Length > 0 ? segments[^1] : "Unknown";
        }

        private static string GetEpisodeInfo(string filmId)
        {
            // Basic mapping of film IDs to episodes (this could be enhanced with actual API calls)
            var episodes = new Dictionary<string, string>
            {
                { "1", "Episode IV - A New Hope" },
                { "2", "Episode V - The Empire Strikes Back" },
                { "3", "Episode VI - Return of the Jedi" },
                { "4", "Episode I - The Phantom Menace" },
                { "5", "Episode II - Attack of the Clones" },
                { "6", "Episode III - Revenge of the Sith" }
            };
            
            return episodes.TryGetValue(filmId, out var episode) ? episode : $"Film ID: {filmId}";
        }
    }
}