<!-- Use this file to provide workspace-specific custom instructions to Copilot. For more details, visit https://code.visualstudio.com/docs/copilot/copilot-customization#_use-a-githubcopilotinstructionsmd-file -->

# NASA SPACE APPS 2025 - Will It Rain On My Parade?

This is a .NET Web API project for the NASA SPACE APPS competition 2025. The project focuses on predicting weather conditions for parades using NASA's Earthdata services.

## Project Context

- **Competition**: NASA SPACE APPS 2025
- **Challenge**: "Will It Rain On My Parade?"
- **Technology Stack**: .NET 8 Web API, NASA Earthdata API integration, Docker containerization
- **Purpose**: Provide weather predictions for outdoor events, specifically parades
- **Deployment**: Supports Docker for cloud deployment

## Key Components

1. **EarthdataService**: Handles integration with NASA's Earthdata API for retrieving climate and precipitation data
2. **ParadeWeatherController**: Main API controller providing endpoints for weather forecasting
3. **Models**: WeatherData, PrecipitationForecast, ParadeWeatherResponse for data structures

## API Endpoints

- `GET /api/paradeweather/forecast` - Main endpoint for parade weather prediction
- `GET /api/paradeweather/search-granules` - Search NASA climate data
- `GET /api/paradeweather/download-granule` - Download specific data files
- `GET /api/paradeweather/health` - Service health check
- `GET /api/paradeweather/datasets` - Available NASA datasets info

## Development Guidelines

- Always use proper async/await patterns for HTTP calls
- Include comprehensive error handling and logging
- Follow RESTful API design principles
- Use dependency injection for services
- Implement proper validation for input parameters
- Document API endpoints with XML comments for OpenAPI/Swagger

## NASA Earthdata Integration

- Uses HTTP Bearer token authentication
- Integrates with Common Metadata Repository (CMR) API
- Focuses on precipitation datasets: GPM_3IMERGDF, GLDAS_NOAH025_3H, TRMM_3B42_Daily
- Implements proper retry logic and timeout handling

## Configuration

- Store API tokens securely using configuration system or user secrets
- Use dependency injection for HttpClient to avoid socket exhaustion
- Configure CORS for frontend integration
- Support Docker environment variables for containerized deployments

## Docker & Deployment

- Dockerfile and docker-compose.yml for containerization
- Cloud deployment support for Azure and AWS
- Environment variable-based configuration for secure deployments
