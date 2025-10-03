# NASA SPACE APPS 2025 - Will It Rain On My Parade? 🌧️🎪

A .NET Web API that predicts weather conditions for parades and outdoor events using NASA's Earthdata services.

## 🚀 Overview

This project was created for the NASA SPACE APPS 2025 competition to address the challenge "Will It Rain On My Parade?". The API integrates with NASA's comprehensive climate and precipitation datasets to provide accurate weather forecasting for outdoor events.

## 🌟 Features

- **Real-time Weather Prediction**: Get weather forecasts for any location and date
- **NASA Data Integration**: Leverages multiple NASA precipitation datasets
- **Parade-Specific Analytics**: Tailored recommendations for outdoor events
- **RESTful API**: Easy integration with web and mobile applications
- **Health Monitoring**: Built-in service health checks
- **Comprehensive Logging**: Detailed logging for monitoring and debugging

## 🛠️ Technology Stack

- **.NET 8**: Latest .NET framework for high-performance APIs
- **ASP.NET Core Web API**: RESTful API framework
- **NASA Earthdata API**: Climate and precipitation data source
- **OpenAPI/Swagger**: Interactive API documentation
- **HttpClient Factory**: Efficient HTTP communication
- **Dependency Injection**: Clean architecture patterns

## 📡 NASA Datasets Used

1. **GPM_3IMERGDF** - Global Precipitation Measurement
   - 30-minute temporal resolution
   - 0.1° x 0.1° spatial resolution

2. **GLDAS_NOAH025_3H** - Global Land Data Assimilation System
   - 3-hour temporal resolution
   - 0.25° x 0.25° spatial resolution

3. **TRMM_3B42_Daily** - Tropical Rainfall Measuring Mission
   - Daily temporal resolution
   - 0.25° x 0.25° spatial resolution

## 🚀 Quick Start

### Prerequisites

- .NET 8 SDK
- NASA Earthdata account (for API token)
- Visual Studio Code or Visual Studio

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd NASASpaceAppsAPI
   ```

2. **Configure NASA Earthdata API**
   
   Option A: Using appsettings.json (for development)
   ```json
   {
     "EarthdataApi": {
       "BaseUrl": "https://cmr.earthdata.nasa.gov/",
       "Token": "YOUR_EARTHDATA_API_TOKEN"
     }
   }
   ```

   Option B: Using User Secrets (recommended for development)
   ```bash
   dotnet user-secrets set "EarthdataApi:Token" "YOUR_EARTHDATA_API_TOKEN"
   ```

   Option C: Using Environment Variables (for production)
   ```bash
   export EarthdataApi__Token="YOUR_EARTHDATA_API_TOKEN"
   ```

3. **Install dependencies**
   ```bash
   dotnet restore
   ```

4. **Run the application**
   ```bash
   dotnet run
   ```

5. **Access the API**
   - API Base URL: `https://localhost:7000` or `http://localhost:5000`
   - Swagger Documentation: `https://localhost:7000/swagger`

## 📋 API Endpoints

### Main Endpoint: Will It Rain On My Parade?

```http
GET /api/paradeweather/forecast?latitude=40.7128&longitude=-74.0060&paradeDate=2025-10-15T14:00:00&location=New York
```

**Parameters:**
- `latitude`: Latitude of parade location (-90 to 90)
- `longitude`: Longitude of parade location (-180 to 180)
- `paradeDate`: Date and time of the parade (ISO 8601 format)
- `location`: Name of the location (optional)

**Response:**
```json
{
  "location": "New York",
  "paradeDate": "2025-10-15T14:00:00",
  "willItRainOnMyParade": false,
  "weatherSummary": "Weather analysis shows favorable conditions with only 25% chance of precipitation and minimal rainfall expected (2.1mm).",
  "forecast": [
    {
      "date": "2025-10-15T14:00:00",
      "precipitationMm": 2.1,
      "probability": 0.25,
      "conditions": "Clear",
      "willItRain": false
    }
  ],
  "recommendation": "Great weather expected for your parade! Perfect conditions for outdoor festivities."
}
```

### Additional Endpoints

- **Health Check**: `GET /api/paradeweather/health`
- **Search NASA Data**: `GET /api/paradeweather/search-granules`
- **Download Data**: `GET /api/paradeweather/download-granule`
- **Available Datasets**: `GET /api/paradeweather/datasets`

## 🔧 Configuration

### Required Configuration

```json
{
  "EarthdataApi": {
    "BaseUrl": "https://cmr.earthdata.nasa.gov/",
    "Token": "YOUR_EARTHDATA_API_TOKEN"
  }
}
```

### Getting NASA Earthdata API Token

1. Visit [NASA Earthdata](https://earthdata.nasa.gov/)
2. Create an account or sign in
3. Generate an API token from your profile
4. Configure the token using one of the methods above

## 🧪 Testing

Run the application and test the main endpoint:

```bash
curl "https://localhost:7000/api/paradeweather/forecast?latitude=40.7128&longitude=-74.0060&paradeDate=2025-12-31T12:00:00&location=Times%20Square"
```

## 📚 Development

### Project Structure

```
NASASpaceAppsAPI/
├── Controllers/
│   └── ParadeWeatherController.cs
├── Services/
│   └── EarthdataService.cs
├── Models/
│   └── WeatherData.cs
├── Program.cs
├── appsettings.json
└── README.md
```

### Adding New Features

1. **New Weather Data Sources**: Extend `EarthdataService` to include additional NASA datasets
2. **Enhanced Analytics**: Implement more sophisticated weather prediction algorithms
3. **Caching**: Add Redis or in-memory caching for frequently requested data
4. **Rate Limiting**: Implement rate limiting to protect against API abuse

## 🤝 Contributing

This project was created for the NASA SPACE APPS 2025 competition. Contributions are welcome!

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## 📄 License

This project is part of the NASA SPACE APPS 2025 competition.

## 🏆 NASA SPACE APPS 2025

**Team**: [Your Team Name]  
**Challenge**: Will It Rain On My Parade?  
**Competition**: NASA SPACE APPS 2025  

## 🔗 Useful Links

- [NASA Earthdata](https://earthdata.nasa.gov/)
- [NASA SPACE APPS](https://www.spaceappschallenge.org/)
- [.NET Documentation](https://docs.microsoft.com/dotnet/)
- [ASP.NET Core](https://docs.microsoft.com/aspnet/core/)

## 📞 Support

For questions about this project, please create an issue in the repository or contact the development team.

---

*Made with ❤️ for NASA SPACE APPS 2025*
