# Deploying to Vercel

While Vercel is primarily designed for frontend and serverless applications, you can deploy this .NET API to Vercel with some adjustments.

## Option 1: Deploy as a Docker Container (Recommended for this project)

Vercel supports Docker deployments via [Vercel Platforms](https://vercel.com/docs/platforms/overview). Here's how to do it:

1. **Create a `vercel.json` file in your project root:**

```json
{
  "version": 2,
  "builds": [
    {
      "src": "Dockerfile",
      "use": "@vercel/docker"
    }
  ],
  "routes": [
    {
      "src": "/(.*)",
      "dest": "/"
    }
  ]
}
```

2. **Deploy your project:**

```bash
# Install Vercel CLI
npm i -g vercel

# Login to Vercel
vercel login

# Deploy
vercel
```

3. **Set your environment variables:**

```bash
vercel env add EarthdataApi__Token
```

Then enter your NASA Earthdata API token when prompted.

## Option 2: Serverless .NET (Alternative Approach)

If you prefer to go the serverless route, you'll need to adapt your API to work with Vercel's serverless functions:

1. Create a new project based on Vercel's .NET templates
2. Port your controllers and services to the serverless model
3. Deploy using `vercel deploy`

However, this approach requires significant refactoring of your application architecture and is not recommended for a project of this complexity.

## Limitations with Vercel

Note that Vercel has some limitations for hosting a full .NET API:

- Cold starts may impact performance
- Maximum execution duration is limited
- Some background services might not work as expected

For a production deployment of this API, Railway or Render would be better choices.
