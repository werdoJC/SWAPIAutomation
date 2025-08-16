namespace SWAPIAutomation
{
    class Program
    {
        // Configuration - Update these values for your environment
        private const string DEFAULT_CONNECTION_STRING = 
            "Server=localhost,1433;Database=SWAPIAutomation;User Id=sa;Password=YourStrong@Password123;TrustServerCertificate=true;";
        
        static async Task Main(string[] args)
        {
            Console.WriteLine("🌟 SWAPI Automation - Star Wars Planet Data Collector");
            Console.WriteLine("=" + new string('=', 60));
            Console.WriteLine("This automation fetches Tatooine data from SWAPI and saves it to MSSQL");
            Console.WriteLine();

            try
            {
                // Get configuration from command line or use defaults
                var config = ParseCommandLineArguments(args);
                
                // Handle test mode
                if (config.TestMode)
                {
                    var success = await TestSWAPIConnectivity.RunTest();
                    Environment.ExitCode = success ? 0 : 1;
                    return;
                }
                
                // Display configuration
                DisplayConfiguration(config);
                
                // Confirm execution
                if (!config.AutoRun && !ConfirmExecution())
                {
                    Console.WriteLine("Operation cancelled by user.");
                    return;
                }

                // Execute the automation workflow
                var workflow = new SWAPIAutomationWorkflow(config.ConnectionString, config.OutputDirectory);
                var result = await workflow.ExecuteAsync(config.OverwriteExisting);
                
                // Display results
                result.PrintSummary();
                
                // Set exit code based on success
                Environment.ExitCode = result.OverallSuccess ? 0 : 1;
                
                if (result.OverallSuccess)
                {
                    Console.WriteLine();
                    Console.WriteLine("🎉 Automation completed successfully!");
                    
                    if (!string.IsNullOrEmpty(result.DocumentPath))
                    {
                        Console.WriteLine($"📄 Check your summary document: {result.DocumentPath}");
                    }
                }
                else
                {
                    Console.WriteLine();
                    Console.WriteLine("💥 Automation failed. Please check the error messages above.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine();
                Console.WriteLine($"💥 Fatal error: {ex.Message}");
                
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Details: {ex.InnerException.Message}");
                }
                
                Environment.ExitCode = 1;
            }
            
            Console.WriteLine();
        }

        /// <summary>
        /// Parses command line arguments
        /// </summary>
        private static Configuration ParseCommandLineArguments(string[] args)
        {
            var config = new Configuration
            {
                ConnectionString = DEFAULT_CONNECTION_STRING,
                OutputDirectory = Environment.CurrentDirectory,
                OverwriteExisting = false,
                AutoRun = false
            };

            for (int i = 0; i < args.Length; i++)
            {
                switch (args[i].ToLower())
                {
                    case "--connection":
                    case "-c":
                        if (i + 1 < args.Length)
                        {
                            config.ConnectionString = args[++i];
                        }
                        break;
                        
                    case "--output":
                    case "-o":
                        if (i + 1 < args.Length)
                        {
                            config.OutputDirectory = args[++i];
                        }
                        break;
                        
                    case "--overwrite":
                    case "-w":
                        config.OverwriteExisting = true;
                        break;
                        
                    case "--auto":
                    case "-a":
                        config.AutoRun = true;
                        break;
                        
                    case "--test":
                    case "-t":
                        config.TestMode = true;
                        break;
                        
                    case "--help":
                    case "-h":
                        DisplayHelp();
                        Environment.Exit(0);
                        break;
                }
            }

            return config;
        }

        /// <summary>
        /// Displays current configuration
        /// </summary>
        private static void DisplayConfiguration(Configuration config)
        {
            Console.WriteLine("⚙️  Configuration:");
            Console.WriteLine($"   Database: {GetDatabaseFromConnectionString(config.ConnectionString)}");
            Console.WriteLine($"   Output Directory: {config.OutputDirectory}");
            Console.WriteLine($"   Overwrite Existing: {(config.OverwriteExisting ? "Yes" : "No")}");
            Console.WriteLine($"   Auto Run: {(config.AutoRun ? "Yes" : "No")}");
            Console.WriteLine();
        }

        /// <summary>
        /// Extracts database name from connection string for display
        /// </summary>
        private static string GetDatabaseFromConnectionString(string connectionString)
        {
            try
            {
                var builder = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(connectionString);
                return builder.InitialCatalog ?? "Unknown";
            }
            catch
            {
                return "Unknown";
            }
        }

        /// <summary>
        /// Confirms execution with user
        /// </summary>
        private static bool ConfirmExecution()
        {
            Console.Write("🚀 Do you want to proceed with the automation? (Y/n): ");
            var response = Console.ReadLine()?.Trim().ToLower();
            return string.IsNullOrEmpty(response) || response == "y" || response == "yes";
        }

        /// <summary>
        /// Displays help information
        /// </summary>
        private static void DisplayHelp()
        {
            Console.WriteLine("SWAPI Automation - Command Line Options");
            Console.WriteLine();
            Console.WriteLine("Usage: SWAPIAutomation [options]");
            Console.WriteLine();
            Console.WriteLine("Options:");
            Console.WriteLine("  -c, --connection <string>    Database connection string");
            Console.WriteLine("  -o, --output <directory>     Output directory for documents");
            Console.WriteLine("  -w, --overwrite              Overwrite existing planet data");
            Console.WriteLine("  -a, --auto                   Run without confirmation prompt");
            Console.WriteLine("  -t, --test                   Test SWAPI connectivity only");
            Console.WriteLine("  -h, --help                   Show this help message");
            Console.WriteLine();
            Console.WriteLine("Examples:");
            Console.WriteLine("  SWAPIAutomation");
            Console.WriteLine("  SWAPIAutomation --auto --overwrite");
            Console.WriteLine("  SWAPIAutomation -c \"Server=myserver;Database=SWAPI;...\" -o \"C:\\Output\"");
            Console.WriteLine();
            Console.WriteLine("Default connection string:");
            Console.WriteLine($"  {DEFAULT_CONNECTION_STRING}");
        }
    }

    /// <summary>
    /// Configuration settings for the application
    /// </summary>
    public class Configuration
    {
        public string ConnectionString { get; set; } = string.Empty;
        public string OutputDirectory { get; set; } = string.Empty;
        public bool OverwriteExisting { get; set; }
        public bool AutoRun { get; set; }
        public bool TestMode { get; set; }
    }
}
