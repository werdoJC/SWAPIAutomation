using Newtonsoft.Json;
using SWAPIAutomation.Models;

namespace SWAPIAutomation.Services
{
    public class SWAPIService : IDisposable
    {
        private readonly HttpClient _httpClient;
        private const string SWAPI_BASE_URL = "https://swapi.info/api";
        private const string TATOOINE_URL = $"{SWAPI_BASE_URL}/planets/1/";

        public SWAPIService()
        {
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "SWAPIAutomation/1.0");
        }

        /// <summary>
        /// Fetches planet Tatooine data from SWAPI
        /// </summary>
        /// <returns>Planet object with Tatooine data</returns>
        /// <exception cref="HttpRequestException">Thrown when API request fails</exception>
        /// <exception cref="JsonException">Thrown when JSON parsing fails</exception>
        public async Task<Planet> GetTatooineAsync()
        {
            try
            {
                Console.WriteLine("Fetching Tatooine data from SWAPI...");
                
                var response = await _httpClient.GetAsync(TATOOINE_URL);
                
                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException($"SWAPI request failed with status: {response.StatusCode} - {response.ReasonPhrase}");
                }

                var jsonContent = await response.Content.ReadAsStringAsync();
                
                if (string.IsNullOrWhiteSpace(jsonContent))
                {
                    throw new InvalidOperationException("Empty response received from SWAPI");
                }

                Console.WriteLine("Successfully received data from SWAPI");
                Console.WriteLine($"Response length: {jsonContent.Length} characters");

                var planet = JsonConvert.DeserializeObject<Planet>(jsonContent);
                
                if (planet == null)
                {
                    throw new JsonException("Failed to deserialize planet data from JSON");
                }

                // Set import timestamp
                planet.DateImported = DateTime.Now;

                Console.WriteLine($"Successfully parsed planet: {planet.Name}");
                return planet;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"HTTP Error: {ex.Message}");
                throw;
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"JSON Parsing Error: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected Error: {ex.Message}");
                throw new InvalidOperationException("Failed to fetch Tatooine data", ex);
            }
        }

        /// <summary>
        /// Tests SWAPI connectivity
        /// </summary>
        /// <returns>True if SWAPI is accessible, false otherwise</returns>
        public async Task<bool> TestConnectivityAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{SWAPI_BASE_URL}/planets/");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
}