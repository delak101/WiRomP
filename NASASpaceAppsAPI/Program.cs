using System.Net.Http.Headers;
using NASASpaceAppsAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Add Swagger/OpenAPI services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "NASA SPACE APPS 2025 - Will It Rain On My Parade?",
        Version = "v1",
        Description = "API for predicting weather conditions during parades using NASA Earthdata",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "NASA SPACE APPS Team",
            Email = "team@nasaspaceapps.com"
        }
    });
    
    // Include XML comments if available
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

// Configure NASA Earthdata API client
var earthdataApiToken = builder.Configuration["EarthdataApi:Token"];
var earthdataApiBaseUrl = builder.Configuration["EarthdataApi:BaseUrl"];

if (string.IsNullOrEmpty(earthdataApiToken))
{
    // For development, we'll continue without token but warn users
    Console.WriteLine("WARNING: Earthdata API token is not configured. Please set EarthdataApi:Token in appsettings.json or user secrets.");
}

builder.Services.AddHttpClient("EarthdataClient", client =>
{
    if (!string.IsNullOrEmpty(earthdataApiBaseUrl))
    {
        client.BaseAddress = new Uri(earthdataApiBaseUrl);
    }
    
    if (!string.IsNullOrEmpty(earthdataApiToken))
    {
        client.DefaultRequestHeaders.Authorization = 
            new AuthenticationHeaderValue("Bearer", earthdataApiToken);
    }
    
    client.DefaultRequestHeaders.Accept.Add(
        new MediaTypeWithQualityHeaderValue("application/json"));
    
    // Set reasonable timeout for NASA API calls
    client.Timeout = TimeSpan.FromMinutes(5);
});

// Register the EarthdataService
builder.Services.AddScoped<EarthdataService>();

// Add CORS for frontend applications
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "NASA SPACE APPS API v1");
        options.RoutePrefix = "swagger";
        options.DocumentTitle = "NASA SPACE APPS - Will It Rain On My Parade?";
    });
}

app.UseHttpsRedirection();

app.UseCors();

app.UseAuthorization();

app.MapControllers();

// Add a simple welcome endpoint
app.MapGet("/", () => new
{
    Title = "NASA SPACE APPS 2025 - Will It Rain On My Parade?",
    Description = "API for accessing comprehensive historical weather data from NASA Earthdata for AI model training and prediction",
    Version = "2.0.0",
    Purpose = "Provides historical weather data with comprehensive parameters (Temperature, Precipitation, Wind, Cloud Cover, Soil Moisture, etc.) for AI teams to build prediction models",
    MainEndpoint = "/api/paradeweather/historical-data",
    Endpoints = new
    {
        HistoricalWeatherData = "/api/paradeweather/historical-data",
        SearchGranules = "/api/paradeweather/search-granules", 
        DownloadGranule = "/api/paradeweather/download-granule",
        HealthCheck = "/api/paradeweather/health",
        AvailableDatasets = "/api/paradeweather/datasets",
        ParadeWeatherForecast = "/api/paradeweather/forecast (DEPRECATED - use historical-data instead)"
    },
    WeatherParameters = new[]
    {
        "Temperature (Min, Max, Avg, Surface)",
        "Precipitation (Total, Rate, Snow Depth)",
        "Wind (Speed, Direction, Gusts)",
        "Cloud Cover & Optical Thickness",
        "Atmospheric Pressure & Humidity",
        "Soil Moisture & Temperature",
        "Solar Radiation & UV Index",
        "Vegetation Index (NDVI)",
        "Visibility & Dew Point"
    },
    SampleQuery = "/api/paradeweather/historical-data?latitude=40.7128&longitude=-74.0060&startDate=2024-01-01&endDate=2024-12-31&location=New York (returns ALL data types by default)",
    SampleQueryWithFilter = "/api/paradeweather/historical-data?latitude=40.7128&longitude=-74.0060&startDate=2024-01-01&endDate=2024-12-31&location=New York&dataTypes=temperature,precipitation,wind (returns only specified types)",
    Documentation = "Visit /swagger for interactive API documentation"
});

app.Run();
