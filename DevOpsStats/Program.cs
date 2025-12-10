using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

Console.WriteLine("Starting Azure DevOps Stats Collector");



var config = LoadConfiguration();
IAzureDevOpsService devOps = CreateDevOpsService(config);
var connString = config.GetConnectionString("StatsDb");

// Create a timer that runs every 5 minutes
var timer = new System.Timers.Timer(TimeSpan.FromMinutes(5).TotalMilliseconds);
timer.Elapsed += async (_, __) => await CollectAndStoreStatsAsync(devOps, connString);
timer.AutoReset = true;
timer.Enabled = true;

// Run immediately once at startup
await CollectAndStoreStatsAsync(devOps, connString);

Console.WriteLine("Collector is running. Press ENTER to exit.");
Console.ReadLine();


// ---------------- Helper Methods ----------------

/// <summary>
/// Loads configuration from appsettings.json.
/// </summary>
static IConfiguration LoadConfiguration()
{
    return new ConfigurationBuilder()
        .SetBasePath(AppContext.BaseDirectory)
        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
        .Build();
}

/// <summary>
/// creates an instance of the Azure DevOps service with validated configuration.
/// </summary>
static IAzureDevOpsService CreateDevOpsService(IConfiguration config)
{
    var org = config["AzureDevOps:Organization"];
    var project = config["AzureDevOps:Project"];
    var pat = config["AzureDevOps:PatToken"];

    bool hasError = false;

    // Validate required config
    if (string.IsNullOrWhiteSpace(org))
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("[CONFIG ERROR] AzureDevOps:Organization is missing in appsettings.json.");
        Console.WriteLine("Please set your Azure DevOps organization name.");
        Console.ResetColor();
        hasError = true;
    }

    if (string.IsNullOrWhiteSpace(project))
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("[CONFIG ERROR] AzureDevOps:Project is missing in appsettings.json.");
        Console.WriteLine("Please set your Azure DevOps project name.");
        Console.ResetColor();
        hasError = true;
    }

    if (string.IsNullOrWhiteSpace(pat) || pat.StartsWith("INSERT"))
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("[CONFIG ERROR] AzureDevOps:PatToken is missing or still set to the placeholder.");
        Console.WriteLine("Please insert your Azure DevOps Personal Access Token.");
        Console.ResetColor();
        hasError = true;
    }

    if (hasError)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\nApplication cannot continue due to missing configuration.");
        Console.WriteLine("Fix the values in appsettings.json and try again.");
        Console.ResetColor();
        Environment.Exit(1);  // STOP the application
    }

    return new AzureDevOpsService(org, project, pat);
}


/// <summary>
/// Collects work item statistics and persists them to the database.
/// </summary>
static async Task CollectAndStoreStatsAsync(IAzureDevOpsService devOps, string connString)
{
    try
    {
        var timestamp = DateTime.Now;

        var featureCount = await devOps.CountWorkItems("Feature");
        var bugCount = await devOps.CountWorkItems("Bug");

        LogToConsole(timestamp, featureCount, bugCount);

        await InsertStatsIntoDatabase(timestamp, featureCount, bugCount, connString);
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[ERROR] {ex.Message}");
        Console.ResetColor();
    }
}

/// <summary>
/// Logs statistics entry to the console.
/// </summary>
static void LogToConsole(DateTime time, int featureCount, int bugCount)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write($"[{time:yyyy-MM-dd HH:mm:ss}] ");
    Console.ResetColor();

    Console.WriteLine($"Features: {featureCount}, Bugs: {bugCount}");
}

/// <summary>
/// Inserts a statistics entry into the SQL database.
/// </summary>
static async Task InsertStatsIntoDatabase(DateTime timestamp, int features, int bugs, string connString)
{
    const string sql = @"
        INSERT INTO ProjectStats (Timestamp, FeatureCount, BugCount)
        VALUES (@ts, @f, @b);
    ";

    await using var conn = new SqlConnection(connString);
    await conn.OpenAsync();

    await using var cmd = new SqlCommand(sql, conn);

    cmd.Parameters.AddWithValue("@ts", timestamp);
    cmd.Parameters.AddWithValue("@f", features);
    cmd.Parameters.AddWithValue("@b", bugs);

    await cmd.ExecuteNonQueryAsync();
}
