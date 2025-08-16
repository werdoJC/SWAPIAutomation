using SWAPIAutomation.Services;

namespace SWAPIAutomation
{
    /// <summary>
    /// Simple test class to verify SWAPI connectivity and data parsing
    /// Run this independently to test API functionality without database
    /// </summary>
    public class TestSWAPIConnectivity
    {
        public static async Task<bool> RunTest()
        {
            Console.WriteLine("🧪 Testing SWAPI Connectivity and Data Parsing");
            Console.WriteLine("=" + new string('=', 50));
            
            try
            {
                using var swapiService = new SWAPIService();
                
                // Test 1: Basic connectivity
                Console.WriteLine("Test 1: Testing SWAPI connectivity...");
                var isConnected = await swapiService.TestConnectivityAsync();
                Console.WriteLine($"   Result: {(isConnected ? "✅ Connected" : "❌ Failed")}");
                
                if (!isConnected)
                {
                    Console.WriteLine("❌ Cannot connect to SWAPI. Check internet connection.");
                    return false;
                }
                
                // Test 2: Fetch Tatooine data
                Console.WriteLine();
                Console.WriteLine("Test 2: Fetching Tatooine data...");
                var planet = await swapiService.GetTatooineAsync();
                
                Console.WriteLine($"   Planet Name: {planet.Name}");
                Console.WriteLine($"   Climate: {planet.Climate}");
                Console.WriteLine($"   Terrain: {planet.Terrain}");
                Console.WriteLine($"   Population: {planet.Population}");
                Console.WriteLine($"   Diameter: {planet.Diameter} km");
                Console.WriteLine($"   Residents: {planet.Residents?.Count ?? 0} characters");
                Console.WriteLine($"   Films: {planet.Films?.Count ?? 0} movies");
                Console.WriteLine($"   Import Time: {planet.DateImported}");
                
                // Test 3: Document generation
                Console.WriteLine();
                Console.WriteLine("Test 3: Testing document generation...");
                var documentService = new DocumentService();
                var documentPath = await documentService.CreatePlanetSummaryAsync(planet);
                Console.WriteLine($"   ✅ Document created: {documentPath}");
                
                // Display document content preview
                if (File.Exists(documentPath))
                {
                    var content = await File.ReadAllTextAsync(documentPath);
                    var lines = content.Split('\n').Take(10);
                    Console.WriteLine();
                    Console.WriteLine("📄 Document Preview (first 10 lines):");
                    foreach (var line in lines)
                    {
                        Console.WriteLine($"   {line}");
                    }
                    Console.WriteLine("   ...");
                }
                
                Console.WriteLine();
                Console.WriteLine("✅ All tests passed! SWAPI integration is working correctly.");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine();
                Console.WriteLine($"❌ Test failed: {ex.Message}");
                return false;
            }
        }
    }
}