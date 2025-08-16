using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using SWAPIAutomation.Models;

namespace SWAPIAutomation.Services
{
    public class DatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        /// <summary>
        /// Tests database connectivity
        /// </summary>
        /// <returns>True if connection successful, false otherwise</returns>
        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();
                Console.WriteLine("Database connection test successful");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database connection test failed: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Inserts planet data into the Planet table
        /// </summary>
        /// <param name="planet">Planet object to insert</param>
        /// <returns>True if successful, false otherwise</returns>
        /// <exception cref="SqlException">Thrown when SQL operation fails</exception>
        public async Task<bool> InsertPlanetAsync(Planet planet)
        {
            if (planet == null)
                throw new ArgumentNullException(nameof(planet));

            const string insertQuery = @"
                INSERT INTO [dbo].[Planet] 
                (
                    [Name], [RotationPeriod], [OrbitalPeriod], [Diameter], 
                    [Climate], [Gravity], [Terrain], [SurfaceWater], 
                    [Population], [Residents], [Films], [Created], 
                    [Edited], [Url], [DateImported]
                ) 
                VALUES 
                (
                    @Name, @RotationPeriod, @OrbitalPeriod, @Diameter, 
                    @Climate, @Gravity, @Terrain, @SurfaceWater, 
                    @Population, @Residents, @Films, @Created, 
                    @Edited, @Url, @DateImported
                )";

            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                using var command = new SqlCommand(insertQuery, connection);
                
                // Add parameters
                command.Parameters.AddWithValue("@Name", planet.Name ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@RotationPeriod", planet.RotationPeriod ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@OrbitalPeriod", planet.OrbitalPeriod ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Diameter", planet.Diameter ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Climate", planet.Climate ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Gravity", planet.Gravity ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Terrain", planet.Terrain ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@SurfaceWater", planet.SurfaceWater ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Population", planet.Population ?? (object)DBNull.Value);
                
                // Serialize arrays to JSON
                command.Parameters.AddWithValue("@Residents", 
                    planet.Residents?.Any() == true ? JsonConvert.SerializeObject(planet.Residents) : (object)DBNull.Value);
                command.Parameters.AddWithValue("@Films", 
                    planet.Films?.Any() == true ? JsonConvert.SerializeObject(planet.Films) : (object)DBNull.Value);
                
                command.Parameters.AddWithValue("@Created", 
                    planet.Created != default ? planet.Created : (object)DBNull.Value);
                command.Parameters.AddWithValue("@Edited", 
                    planet.Edited != default ? planet.Edited : (object)DBNull.Value);
                command.Parameters.AddWithValue("@Url", planet.Url ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@DateImported", planet.DateImported);

                var rowsAffected = await command.ExecuteNonQueryAsync();
                
                if (rowsAffected > 0)
                {
                    Console.WriteLine($"Successfully inserted planet '{planet.Name}' into database");
                    return true;
                }
                else
                {
                    Console.WriteLine("No rows were inserted into the database");
                    return false;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error inserting planet: {ex.Message}");
                Console.WriteLine($"SQL Error Number: {ex.Number}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error inserting planet: {ex.Message}");
                throw new InvalidOperationException("Failed to insert planet data", ex);
            }
        }

        /// <summary>
        /// Checks if a planet with the given name already exists
        /// </summary>
        /// <param name="planetName">Name of the planet to check</param>
        /// <returns>True if planet exists, false otherwise</returns>
        public async Task<bool> PlanetExistsAsync(string planetName)
        {
            if (string.IsNullOrWhiteSpace(planetName))
                return false;

            const string checkQuery = "SELECT COUNT(1) FROM [dbo].[Planet] WHERE [Name] = @Name";

            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                using var command = new SqlCommand(checkQuery, connection);
                command.Parameters.AddWithValue("@Name", planetName);

                var result = await command.ExecuteScalarAsync();
                var count = result != null ? (int)result : 0;
                return count > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking if planet exists: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Deletes existing planet records for re-import scenarios
        /// </summary>
        /// <param name="planetName">Name of the planet to delete</param>
        /// <returns>Number of rows deleted</returns>
        public async Task<int> DeletePlanetAsync(string planetName)
        {
            if (string.IsNullOrWhiteSpace(planetName))
                return 0;

            const string deleteQuery = "DELETE FROM [dbo].[Planet] WHERE [Name] = @Name";

            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                using var command = new SqlCommand(deleteQuery, connection);
                command.Parameters.AddWithValue("@Name", planetName);

                var rowsDeleted = await command.ExecuteNonQueryAsync();
                
                if (rowsDeleted > 0)
                {
                    Console.WriteLine($"Deleted {rowsDeleted} existing record(s) for planet '{planetName}'");
                }

                return rowsDeleted;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting planet: {ex.Message}");
                throw;
            }
        }
    }
}