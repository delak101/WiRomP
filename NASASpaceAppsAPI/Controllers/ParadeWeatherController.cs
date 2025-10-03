using Microsoft.AspNetCore.Mvc;
using NASASpaceAppsAPI.Models;
using NASASpaceAppsAPI.Services;

namespace NASASpaceAppsAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ParadeWeatherController : ControllerBase
    {
        private readonly EarthdataService _earthdataService;
        private readonly ILogger<ParadeWeatherController> _logger;

        public ParadeWeatherController(EarthdataService earthdataService, ILogger<ParadeWeatherController> logger)
        {
            _earthdataService = earthdataService;
            _logger = logger;
        }

        /// <summary>
        /// Get comprehensive historical weather data for AI model training and prediction
        /// </summary>
        /// <param name="latitude">Latitude of the location</param>
        /// <param name="longitude">Longitude of the location</param>
        /// <param name="startDate">Start date for historical data</param>
        /// <param name="endDate">End date for historical data</param>
        /// <param name="location">Name of the location (optional)</param>
        /// <param name="dataTypes">Specific data types to retrieve (optional, comma-separated). If not specified, ALL available data types will be returned: temperature,precipitation,wind,cloud_cover,soil_moisture,atmospheric_pressure,humidity,solar_radiation,vegetation</param>
        /// <returns>Historical weather data with comprehensive parameters</returns>
        [HttpGet("historical-data")]
        public async Task<ActionResult<WeatherForecastResponse>> GetHistoricalWeatherData(
            [FromQuery] double latitude,
            [FromQuery] double longitude,
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate,
            [FromQuery] string location = "Unknown Location",
            [FromQuery] string? dataTypes = null)
        {
            try
            {
                _logger.LogInformation("Received historical weather data request for {Location} ({Lat}, {Lon}) from {Start} to {End}", 
                    location, latitude, longitude, startDate, endDate);

                // Validate input parameters
                if (latitude < -90 || latitude > 90)
                    return BadRequest("Latitude must be between -90 and 90 degrees");

                if (longitude < -180 || longitude > 180)
                    return BadRequest("Longitude must be between -180 and 180 degrees");

                if (startDate >= endDate)
                    return BadRequest("Start date must be before end date");

                if ((endDate - startDate).TotalDays > 365)
                    return BadRequest("Date range cannot exceed 365 days");

                // Parse requested data types - if none specified, use ALL available data types
                var requestedDataTypes = string.IsNullOrEmpty(dataTypes) 
                    ? new List<string>() // Empty list will trigger all data types in the service
                    : dataTypes.Split(',', StringSplitOptions.RemoveEmptyEntries)
                             .Select(dt => dt.Trim().ToLower())
                             .ToList();

                // Log what data types will be retrieved
                var dataTypesMessage = requestedDataTypes.Any() 
                    ? $"Requested data types: {string.Join(", ", requestedDataTypes)}"
                    : "All available data types will be retrieved";
                
                _logger.LogInformation("Fetching weather data for {Location}: {DataTypesMessage}", location, dataTypesMessage);

                var weatherData = await _earthdataService.GetHistoricalWeatherData(
                    latitude, longitude, startDate, endDate, location, requestedDataTypes);
                
                _logger.LogInformation("Successfully retrieved {RecordCount} weather records for {Location} with {DataTypeCount} data types", 
                    weatherData.TotalRecords, location, weatherData.DataSources.Count);

                return Ok(weatherData);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP error occurred while fetching weather data");
                return StatusCode(503, new { 
                    error = "NASA Earthdata service temporarily unavailable", 
                    details = ex.Message 
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while processing weather data request");
                return StatusCode(500, new { 
                    error = "Internal server error", 
                    details = ex.Message 
                });
            }
        }

        /// <summary>
        /// Get weather forecast for a parade - DEPRECATED: Use historical-data endpoint instead
        /// </summary>
        /// <param name="latitude">Latitude of the parade location</param>
        /// <param name="longitude">Longitude of the parade location</param>
        /// <param name="paradeDate">Date and time of the parade</param>
        /// <param name="location">Name of the parade location (optional)</param>
        /// <returns>Weather forecast with rain prediction</returns>
        [HttpGet("forecast")]
        [Obsolete("This endpoint is deprecated. Use 'historical-data' endpoint for comprehensive weather data.")]
        public async Task<ActionResult<WeatherForecastResponse>> GetParadeWeatherForecast(
            [FromQuery] double latitude,
            [FromQuery] double longitude,
            [FromQuery] DateTime paradeDate,
            [FromQuery] string location = "Unknown Location")
        {
            try
            {
                _logger.LogInformation("Received parade weather request for {Location} on {ParadeDate} (DEPRECATED ENDPOINT)", location, paradeDate);

                // Redirect to use historical data approach
                var endDate = paradeDate;
                var startDate = paradeDate.AddDays(-30); // Get 30 days of historical data

                return await GetHistoricalWeatherData(latitude, longitude, startDate, endDate, location, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in deprecated forecast endpoint");
                return StatusCode(500, new { 
                    error = "Internal server error", 
                    details = ex.Message,
                    note = "This endpoint is deprecated. Please use '/api/paradeweather/historical-data' instead."
                });
            }
        }

        /// <summary>
        /// Search NASA climate data granules
        /// </summary>
        /// <param name="shortName">Short name of the dataset (e.g., GPM_3IMERGDF)</param>
        /// <param name="start">Start date for data search</param>
        /// <param name="end">End date for data search</param>
        /// <returns>Raw granule search results from NASA</returns>
        [HttpGet("search-granules")]
        public async Task<IActionResult> SearchGranules(
            [FromQuery] string shortName,
            [FromQuery] DateTime start,
            [FromQuery] DateTime end)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(shortName))
                    return BadRequest("Dataset short name is required");

                if (start >= end)
                    return BadRequest("Start date must be before end date");

                _logger.LogInformation("Searching granules for dataset: {ShortName} from {Start} to {End}", 
                    shortName, start, end);

                // Use default coordinates for basic granule search (global)
                var granules = await _earthdataService.SearchGranules(shortName, start, end, 0, 0, 180);
                return Ok(granules);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP error occurred while searching granules");
                return StatusCode((int)(ex.Data["StatusCode"] ?? 503), new { error = "NASA Earthdata service error", details = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while searching granules");
                return StatusCode(500, new { error = "Internal server error", details = ex.Message });
            }
        }

        /// <summary>
        /// Download a specific granule file
        /// </summary>
        /// <param name="downloadUrl">Direct download URL for the granule</param>
        /// <returns>File stream of the granule data</returns>
        [HttpGet("download-granule")]
        public async Task<IActionResult> DownloadGranule([FromQuery] string downloadUrl)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(downloadUrl))
                    return BadRequest("Download URL is required");

                if (!Uri.IsWellFormedUriString(downloadUrl, UriKind.Absolute))
                    return BadRequest("Invalid download URL format");

                _logger.LogInformation("Downloading granule from: {DownloadUrl}", downloadUrl);

                var stream = await _earthdataService.DownloadGranule(downloadUrl);
                var fileName = Path.GetFileName(new Uri(downloadUrl).LocalPath) ?? "granule_data";
                
                return File(stream, "application/octet-stream", fileName);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP error occurred while downloading granule");
                return StatusCode((int)(ex.Data["StatusCode"] ?? 503), new { error = "Download service error", details = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while downloading granule");
                return StatusCode(500, new { error = "Internal server error", details = ex.Message });
            }
        }

        /// <summary>
        /// Health check endpoint to verify NASA Earthdata connectivity
        /// </summary>
        /// <returns>Service health status</returns>
        [HttpGet("health")]
        public async Task<IActionResult> HealthCheck()
        {
            try
            {
                // Try a simple search to verify connectivity (global search)
                var testDate = DateTime.UtcNow.AddDays(-1);
                await _earthdataService.SearchGranules("GPM_3IMERGDF", testDate, testDate, 0, 0, 180);
                
                return Ok(new { 
                    status = "healthy", 
                    message = "NASA Earthdata service is accessible",
                    timestamp = DateTime.UtcNow 
                });
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Health check failed");
                return StatusCode(503, new { 
                    status = "unhealthy", 
                    message = "NASA Earthdata service is not accessible",
                    error = ex.Message,
                    timestamp = DateTime.UtcNow 
                });
            }
        }

        /// <summary>
        /// Get information about available NASA datasets and weather parameters
        /// </summary>
        /// <returns>Comprehensive list of available datasets and weather parameters for AI model training</returns>
        [HttpGet("datasets")]
        public IActionResult GetAvailableDatasets()
        {
            var datasets = new[]
            {
                new { 
                    ShortName = "GPM_3IMERGDF",
                    Name = "Global Precipitation Measurement",
                    Description = "Global precipitation data with 30-minute temporal resolution",
                    Resolution = "0.1° x 0.1°",
                    UpdateFrequency = "30 minutes",
                    Parameters = new[] { "Precipitation Total", "Precipitation Rate", "Snow Depth" }
                },
                new { 
                    ShortName = "GLDAS_NOAH025_3H",
                    Name = "Global Land Data Assimilation System",
                    Description = "Land surface model data including temperature, soil moisture, and evapotranspiration",
                    Resolution = "0.25° x 0.25°",
                    UpdateFrequency = "3 hours",
                    Parameters = new[] { "Temperature", "Soil Moisture", "Soil Temperature", "Evapotranspiration", "Snow Depth" }
                },
                new { 
                    ShortName = "MERRA2_400",
                    Name = "Modern-Era Retrospective Analysis for Research and Applications",
                    Description = "Atmospheric reanalysis data including wind, pressure, and humidity",
                    Resolution = "0.5° x 0.625°",
                    UpdateFrequency = "1 hour",
                    Parameters = new[] { "Wind Speed", "Wind Direction", "Atmospheric Pressure", "Humidity", "Temperature" }
                },
                new { 
                    ShortName = "MODIS_Terra_Cloud",
                    Name = "MODIS Cloud Properties",
                    Description = "Cloud cover and optical properties from Terra satellite",
                    Resolution = "1 km",
                    UpdateFrequency = "Daily",
                    Parameters = new[] { "Cloud Cover", "Cloud Optical Thickness", "Cloud Top Temperature" }
                },
                new { 
                    ShortName = "CERES_EBAF_TOA",
                    Name = "Clouds and Earth's Radiant Energy System",
                    Description = "Top-of-atmosphere radiation budget data",
                    Resolution = "1° x 1°",
                    UpdateFrequency = "Monthly",
                    Parameters = new[] { "Solar Radiation", "Net Radiation", "UV Index" }
                },
                new { 
                    ShortName = "AIRS_L3_RetStd",
                    Name = "Atmospheric Infrared Sounder",
                    Description = "Atmospheric temperature and humidity profiles",
                    Resolution = "1° x 1°",
                    UpdateFrequency = "Daily",
                    Parameters = new[] { "Humidity", "Temperature Profile", "Dew Point" }
                },
                new { 
                    ShortName = "MOD13Q1",
                    Name = "MODIS Vegetation Indices",
                    Description = "16-day composite vegetation index data",
                    Resolution = "250m",
                    UpdateFrequency = "16 days",
                    Parameters = new[] { "NDVI", "EVI", "Vegetation Health" }
                }
            };

            var availableParameters = new
            {
                Temperature = new[] { "Min", "Max", "Average", "Surface Temperature" },
                Precipitation = new[] { "Total", "Rate", "Snow Depth" },
                Wind = new[] { "Speed Average", "Speed Max", "Direction", "Gust Speed" },
                Atmospheric = new[] { "Pressure", "Humidity", "Dew Point", "Visibility" },
                Cloud = new[] { "Cover Percentage", "Optical Thickness", "Top Temperature" },
                Soil = new[] { "Moisture", "Temperature" },
                Radiation = new[] { "Solar", "Net", "UV Index" },
                Vegetation = new[] { "NDVI", "EVI", "Health Index" },
                Derived = new[] { "Evapotranspiration", "Weather Conditions", "Data Quality Score" }
            };

            return Ok(new { 
                datasets,
                availableParameters,
                supportedDataTypes = new[] 
                { 
                    "temperature", "precipitation", "wind", "cloud_cover", 
                    "atmospheric_pressure", "humidity", "soil_moisture", 
                    "solar_radiation", "vegetation"
                },
                note = "By default, ALL weather parameters are returned when calling the historical-data endpoint. Use the 'dataTypes' parameter only if you want to filter specific parameters.",
                usage = "Default behavior: Returns ALL data types. Use 'dataTypes' parameter to filter specific types if needed.",
                example = "/api/paradeweather/historical-data?latitude=40.7&longitude=-74.0&startDate=2024-01-01&endDate=2024-12-31 (returns ALL data)",
                exampleFiltered = "/api/paradeweather/historical-data?latitude=40.7&longitude=-74.0&startDate=2024-01-01&endDate=2024-12-31&dataTypes=temperature,precipitation",
                documentation = "https://earthdata.nasa.gov/"
            });
        }
    }
}
