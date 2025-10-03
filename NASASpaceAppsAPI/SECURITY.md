# Secure Token Handling Guide

This guide explains how to securely handle your NASA Earthdata API token when deploying your application.

## Local Development

For local development, use one of these methods:

### 1. User Secrets (Recommended for Development)

```powershell
# For Windows (PowerShell)
dotnet user-secrets init
dotnet user-secrets set "EarthdataApi:Token" "your-actual-token-here"
```

```bash
# For macOS/Linux
dotnet user-secrets init
dotnet user-secrets set "EarthdataApi:Token" "your-actual-token-here"
```

### 2. Environment Variables

```powershell
# For Windows (PowerShell)
$env:EarthdataApi__Token="your-actual-token-here"
```

```bash
# For macOS/Linux
export EarthdataApi__Token="your-actual-token-here"
```

## Cloud Deployment

For each deployment platform, set the token as an environment variable:

### Railway

1. Go to your project in Railway
2. Click "Variables"
3. Add a new variable:
   - Key: `EarthdataApi__Token`
   - Value: `your-actual-token-here`

### Render

1. Go to your service in Render
2. Navigate to "Environment"
3. Add a new environment variable:
   - Key: `EarthdataApi__Token`
   - Value: `your-actual-token-here`

### Azure

```bash
az webapp config appsettings set --resource-group your-resource-group --name your-app-name --settings EarthdataApi__Token="your-actual-token-here"
```

### AWS Elastic Beanstalk

1. Go to your environment in the Elastic Beanstalk Console
2. Navigate to "Configuration" > "Software"
3. Under "Environment properties", add:
   - Key: `EarthdataApi__Token`
   - Value: `your-actual-token-here`

## Kubernetes

For Kubernetes deployment, update the `kubernetes-deployment.yml` file:

1. Generate a base64-encoded token:
   ```bash
   echo -n "your-actual-token-here" | base64
   ```

2. Replace `YOUR_BASE64_ENCODED_TOKEN` in the Secret section of the file with the output

## Important Security Notes

- Never commit your actual token to version control
- Rotate your token regularly according to NASA's security policies
- Use secret management solutions for production environments
- Consider implementing a token refresh mechanism for long-running applications
