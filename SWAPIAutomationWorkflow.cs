using SWAPIAutomation.Models;
using SWAPIAutomation.Services;

namespace SWAPIAutomation
{
    public class SWAPIAutomationWorkflow(string connectionString, string? outputDirectory = null)
	{
        private readonly SWAPIService _swapiService = new SWAPIService();
        private readonly DatabaseService _databaseService = new DatabaseService(connectionString);
        private readonly DocumentService _documentService = new DocumentService(outputDirectory);

		/// <summary>
		/// Executes the complete SWAPI automation workflow
		/// </summary>
		/// <param name="overwriteExisting">Whether to overwrite existing planet data</param>
		/// <returns>Workflow execution result</returns>
		public async Task<WorkflowResult> ExecuteAsync(bool overwriteExisting = false)
        {
            var result = new WorkflowResult
            {
                StartTime = DateTime.Now
            };

            Console.WriteLine("🚀 Starting SWAPI Automation Workflow");
            Console.WriteLine("=" + new string('=', 50));
            Console.WriteLine();

            try
            {
                // Step 1: Test connectivity
                await TestConnectivity(result);
                if (!result.ConnectivitySuccess)
                {
                    result.OverallSuccess = false;
                    result.ErrorMessage = "Connectivity tests failed";
                    return result;
                }

                // Step 2: Fetch planet data from SWAPI
                var planet = await FetchPlanetData(result);
                if (planet == null)
                {
                    result.OverallSuccess = false;
                    result.ErrorMessage = "Failed to fetch planet data";
                    return result;
                }

                // Step 3: Handle existing data
                await HandleExistingData(planet, overwriteExisting, result);

                // Step 4: Save to database
                await SaveToDatabase(planet, result);
                if (!result.DatabaseSuccess)
                {
                    result.OverallSuccess = false;
                    result.ErrorMessage = "Database operation failed";
                    return result;
                }

                // Step 5: Generate document
                await GenerateDocument(planet, result);

                // Final success
                result.OverallSuccess = true;
                result.PlanetName = planet.Name;

                Console.WriteLine();
                Console.WriteLine("✅ Workflow completed successfully!");
                Console.WriteLine($"📊 Total execution time: {result.ExecutionTime:mm\\:ss}");
            }
            catch (Exception ex)
            {
                result.OverallSuccess = false;
                result.ErrorMessage = ex.Message;
                result.Exception = ex;
                
                Console.WriteLine();
                Console.WriteLine($"❌ Workflow failed: {ex.Message}");
                
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"   Inner exception: {ex.InnerException.Message}");
                }
            }
            finally
            {
                result.EndTime = DateTime.Now;
                _swapiService.Dispose();
            }

            return result;
        }

        /// <summary>
        /// Tests connectivity to SWAPI and database
        /// </summary>
        private async Task TestConnectivity(WorkflowResult result)
        {
            Console.WriteLine("🔍 Step 1: Testing connectivity...");
            
            try
            {
                // Test SWAPI connectivity
                Console.Write("   Testing SWAPI connection... ");
                var swapiConnected = await _swapiService.TestConnectivityAsync();
                if (swapiConnected)
                {
                    Console.WriteLine("✅ Connected");
                }
                else
                {
                    Console.WriteLine("❌ Failed");
                    throw new InvalidOperationException("Cannot connect to SWAPI");
                }

                // Test database connectivity
                Console.Write("   Testing database connection... ");
                var dbConnected = await _databaseService.TestConnectionAsync();
                if (dbConnected)
                {
                    Console.WriteLine("✅ Connected");
                }
                else
                {
                    Console.WriteLine("❌ Failed");
                    throw new InvalidOperationException("Cannot connect to database");
                }

                result.ConnectivitySuccess = true;
                Console.WriteLine("   ✅ All connectivity tests passed");
            }
            catch (Exception ex)
            {
                result.ConnectivitySuccess = false;
                Console.WriteLine($"   ❌ Connectivity test failed: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Fetches planet data from SWAPI
        /// </summary>
        private async Task<Planet?> FetchPlanetData(WorkflowResult result)
        {
            Console.WriteLine();
            Console.WriteLine("📡 Step 2: Fetching Tatooine data from SWAPI...");
            
            try
            {
                var planet = await _swapiService.GetTatooineAsync();
                
                result.ApiSuccess = true;
                result.PlanetData = planet;
                
                Console.WriteLine($"   ✅ Successfully retrieved data for {planet.Name}");
                Console.WriteLine($"   📍 Climate: {planet.Climate}");
                Console.WriteLine($"   🏔️  Terrain: {planet.Terrain}");
                Console.WriteLine($"   👥 Population: {planet.Population}");
                
                return planet;
            }
            catch (Exception ex)
            {
                result.ApiSuccess = false;
                Console.WriteLine($"   ❌ Failed to fetch data: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Handles existing data in database
        /// </summary>
        private async Task HandleExistingData(Planet planet, bool overwriteExisting, WorkflowResult result)
        {
            Console.WriteLine();
            Console.WriteLine("🔍 Step 3: Checking for existing data...");
            
            try
            {
                var exists = await _databaseService.PlanetExistsAsync(planet.Name);
                
                if (exists)
                {
                    Console.WriteLine($"   ⚠️  Planet '{planet.Name}' already exists in database");
                    
                    if (overwriteExisting)
                    {
                        Console.WriteLine("   🗑️  Deleting existing records...");
                        var deletedCount = await _databaseService.DeletePlanetAsync(planet.Name);
                        result.RecordsDeleted = deletedCount;
                        Console.WriteLine($"   ✅ Deleted {deletedCount} existing record(s)");
                    }
                    else
                    {
                        Console.WriteLine("   ℹ️  Will insert as new record (duplicates allowed)");
                    }
                }
                else
                {
                    Console.WriteLine($"   ✅ No existing data found for '{planet.Name}'");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ⚠️  Warning: Could not check existing data: {ex.Message}");
                // Continue execution even if this step fails
            }
        }

        /// <summary>
        /// Saves planet data to database
        /// </summary>
        private async Task SaveToDatabase(Planet planet, WorkflowResult result)
        {
            Console.WriteLine();
            Console.WriteLine("💾 Step 4: Saving to database...");
            
            try
            {
                var success = await _databaseService.InsertPlanetAsync(planet);
                
                result.DatabaseSuccess = success;
                
                if (success)
                {
                    Console.WriteLine($"   ✅ Successfully saved '{planet.Name}' to database");
                }
                else
                {
                    throw new InvalidOperationException("Database insert operation returned false");
                }
            }
            catch (Exception ex)
            {
                result.DatabaseSuccess = false;
                Console.WriteLine($"   ❌ Database save failed: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Generates summary document
        /// </summary>
        private async Task GenerateDocument(Planet planet, WorkflowResult result)
        {
            Console.WriteLine();
            Console.WriteLine("📄 Step 5: Generating summary document...");
            
            try
            {
                var documentPath = await _documentService.CreatePlanetSummaryAsync(planet);
                
                result.DocumentSuccess = true;
                result.DocumentPath = documentPath;
                
                Console.WriteLine($"   ✅ Document created: {Path.GetFileName(documentPath)}");
                Console.WriteLine($"   📁 Location: {documentPath}");
            }
            catch (Exception ex)
            {
                result.DocumentSuccess = false;
                Console.WriteLine($"   ⚠️  Document generation failed: {ex.Message}");
                Console.WriteLine("   ℹ️  Continuing without document (non-critical error)");
                // Document generation failure should not fail the entire workflow
            }
        }
    }

    /// <summary>
    /// Represents the result of the automation workflow execution
    /// </summary>
    public class WorkflowResult
    {
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public TimeSpan ExecutionTime => EndTime - StartTime;
        
        public bool OverallSuccess { get; set; }
        public bool ConnectivitySuccess { get; set; }
        public bool ApiSuccess { get; set; }
        public bool DatabaseSuccess { get; set; }
        public bool DocumentSuccess { get; set; }
        
        public Planet? PlanetData { get; set; }
        public string? PlanetName { get; set; }
        public string? DocumentPath { get; set; }
        public int RecordsDeleted { get; set; }
        
        public string? ErrorMessage { get; set; }
        public Exception? Exception { get; set; }

        public void PrintSummary()
        {
            Console.WriteLine();
            Console.WriteLine("📋 WORKFLOW EXECUTION SUMMARY");
            Console.WriteLine("=" + new string('=', 50));
            Console.WriteLine($"Overall Status:       {(OverallSuccess ? "✅ SUCCESS" : "❌ FAILED")}");
            Console.WriteLine($"Execution Time:       {ExecutionTime:mm\\:ss}");
            Console.WriteLine($"Start Time:           {StartTime:yyyy-MM-dd HH:mm:ss}");
            Console.WriteLine($"End Time:             {EndTime:yyyy-MM-dd HH:mm:ss}");
            Console.WriteLine();
            Console.WriteLine("Step Results:");
            Console.WriteLine($"  Connectivity Test:  {(ConnectivitySuccess ? "✅" : "❌")}");
            Console.WriteLine($"  SWAPI Data Fetch:   {(ApiSuccess ? "✅" : "❌")}");
            Console.WriteLine($"  Database Save:      {(DatabaseSuccess ? "✅" : "❌")}");
            Console.WriteLine($"  Document Creation:  {(DocumentSuccess ? "✅" : "❌")}");
            
            if (!string.IsNullOrEmpty(PlanetName))
            {
                Console.WriteLine($"\nPlanet Processed:     {PlanetName}");
            }
            
            if (RecordsDeleted > 0)
            {
                Console.WriteLine($"Records Deleted:      {RecordsDeleted}");
            }
            
            if (!string.IsNullOrEmpty(DocumentPath))
            {
                Console.WriteLine($"Document Created:     {Path.GetFileName(DocumentPath)}");
            }
            
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                Console.WriteLine($"\n❌ Error: {ErrorMessage}");
            }
            
            Console.WriteLine("=" + new string('=', 50));
        }
    }
}