namespace NASASpaceAppsAPI.Models
{
    public class WeatherDataRequest
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? Location { get; set; }
        public List<string> DataTypes { get; set; } = new();
    }

    public class HistoricalWeatherData
    {
        public DateTime Date { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        
        // Temperature data (Celsius)
        public double? TemperatureMin { get; set; }
        public double? TemperatureMax { get; set; }
        public double? TemperatureAvg { get; set; }
        public double? SurfaceTemperature { get; set; }
        
        // Precipitation data (mm)
        public double? PrecipitationTotal { get; set; }
        public double? PrecipitationRate { get; set; }
        public double? SnowDepth { get; set; }
        
        // Cloud and atmospheric data
        public double? CloudCover { get; set; } // Percentage (0-100)
        public double? CloudOpticalThickness { get; set; }
        public double? AtmosphericPressure { get; set; } // hPa
        public double? Humidity { get; set; } // Percentage (0-100)
        
        // Wind data
        public double? WindSpeedAvg { get; set; } // m/s
        public double? WindSpeedMax { get; set; } // m/s
        public double? WindDirection { get; set; } // Degrees (0-360)
        public double? WindGustSpeed { get; set; } // m/s
        
        // Soil and vegetation data
        public double? SoilMoisture { get; set; } // Percentage (0-100)
        public double? SoilTemperature { get; set; } // Celsius
        public double? Evapotranspiration { get; set; } // mm
        public double? VegetationIndex { get; set; } // NDVI
        
        // Solar and radiation data
        public double? SolarRadiation { get; set; } // W/m²
        public double? UVIndex { get; set; }
        public double? NetRadiation { get; set; } // W/m²
        
        // Additional meteorological data
        public double? Visibility { get; set; } // km
        public double? DewPoint { get; set; } // Celsius
        public string? WeatherConditions { get; set; }
        
        // Data quality and source information
        public string? DataSource { get; set; }
        public double? DataQuality { get; set; } // 0-1 scale
        public List<string> AvailableParameters { get; set; } = new();
    }

    public class WeatherForecastResponse
    {
        public string? Location { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public DateTime RequestStartDate { get; set; }
        public DateTime RequestEndDate { get; set; }
        public List<HistoricalWeatherData> HistoricalData { get; set; } = new();
        public Dictionary<string, string> DataSources { get; set; } = new();
        public int TotalRecords { get; set; }
        public string? Notes { get; set; }
    }

    public class GranuleSearchResult
    {
        public int Hits { get; set; }
        public List<Granule> Items { get; set; } = new();
    }

    public class Granule
    {
        public string? Id { get; set; }
        public string? Title { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string? DownloadUrl { get; set; }
        public Dictionary<string, object>? Properties { get; set; }
    }
}
