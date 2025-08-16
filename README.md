# SWAPI Automation

A .NET console application that automatically fetches Star Wars planet data from SWAPI (Star Wars API) and saves it to a Microsoft SQL Server database.

## Features

- 🌟 Fetches Tatooine planet data from SWAPI (https://swapi.info/)
- 💾 Saves data to Microsoft SQL Server database
- 📄 Generates user-friendly summary document
- 🛡️ Comprehensive error handling and validation
- 🔍 Database connectivity testing
- ⚙️ Command-line configuration options
- 🔄 Option to overwrite existing data

## Prerequisites

- .NET 8.0 or later
- Microsoft SQL Server (2019 or later recommended)
- Network access to SWAPI (https://swapi.info/)

## Quick Start

### 1. Database Setup

Create a database called `SWAPIAutomation` on your SQL Server instance:

```sql
CREATE DATABASE [SWAPIAutomation];
```

Run the database schema script:

```bash
sqlcmd -S localhost -d SWAPIAutomation -i Database/schema.sql
```

### 2. Configuration

Update the connection string in `Program.cs` or use command-line arguments:

```csharp
private const string DEFAULT_CONNECTION_STRING = 
    "Server=YOUR_SERVER;Database=SWAPIAutomation;Integrated Security=true;TrustServerCertificate=true;";
```

### 3. Build and Run

```bash
dotnet build
dotnet run
```

Or run with custom parameters:

```bash
dotnet run -- --connection "Server=myserver;Database=SWAPIAutomation;..." --auto --overwrite
```

## Command Line Options

| Option | Short | Description |
|--------|-------|-------------|
| `--connection` | `-c` | Database connection string |
| `--output` | `-o` | Output directory for documents |
| `--overwrite` | `-w` | Overwrite existing planet data |
| `--auto` | `-a` | Run without confirmation prompt |
| `--help` | `-h` | Show help message |

## Examples

### Basic execution with prompts
```bash
dotnet run
```

### Automated execution with overwrite
```bash
dotnet run -- --auto --overwrite
```

### Custom database and output directory
```bash
dotnet run -- -c "Server=myserver;Database=SWAPI;User Id=user;Password=pass;" -o "C:\Output"
```

## Project Structure

```
SWAPIAutomation/
├── Database/
│   └── schema.sql              # Database schema
├── Models/
│   └── Planet.cs               # Planet data model
├── Services/
│   ├── SWAPIService.cs         # SWAPI API client
│   ├── DatabaseService.cs     # Database operations
│   └── DocumentService.cs     # Document generation
├── SWAPIAutomationWorkflow.cs  # Main workflow orchestration
├── Program.cs                  # Application entry point
└── README.md                   # This file
```

## Database Schema

The application creates the following tables:

- **Planet** - Main table for planet data
- **People** - For character data (empty, future use)
- **Films** - For movie data (empty, future use)
- **Species** - For species data (empty, future use)
- **Vehicles** - For vehicle data (empty, future use)
- **Starships** - For starship data (empty, future use)

## Output

The application generates:

1. **Database Record** - Complete planet data in the Planet table
2. **Summary Document** - User-friendly text file with formatted planet information

Sample output document location: `Tatooine_Summary_20240802_143022.txt`

## Error Handling

The application includes comprehensive error handling for:

- Network connectivity issues
- Database connection problems
- SWAPI API failures
- JSON parsing errors
- File system access issues
- SQL execution errors

## API Reference

**SWAPI Endpoint Used:**
- `GET https://swapi.info/api/planets/1/` - Tatooine planet data

**Data Retrieved:**
- Basic planet information (name, climate, terrain, population)
- Physical characteristics (diameter, gravity, surface water)
- Orbital mechanics (rotation period, orbital period)
- Related entities (residents, films)

## Troubleshooting

### Database Connection Issues
- Verify SQL Server is running
- Check connection string format
- Ensure database exists
- Verify user permissions

### SWAPI Connectivity Issues
- Check internet connection
- Verify SWAPI is accessible: https://swapi.info/
- Check firewall settings

### Build Issues
- Ensure .NET 8.0 SDK is installed
- Restore NuGet packages: `dotnet restore`
- Clean and rebuild: `dotnet clean && dotnet build`

## Dependencies

- Microsoft.Data.SqlClient (6.1.0) - SQL Server connectivity
- Newtonsoft.Json (13.0.3) - JSON serialization

## License

This project is for educational and demonstration purposes.

Star Wars and all related characters and elements are © & ™ Lucasfilm Ltd.