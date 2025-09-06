<#
.SYNOPSIS
Run SLMS.API container with required configurations
#>

# Build the Docker image
docker build -t slms-api .

# Create necessary directories if they don't exist
New-Item -ItemType Directory -Force -Path ".\config"

# Run the container with volume mounts for credentials
docker run -d `
    -p 5279:5279 `
    -v "$(Get-Location)\SLMS.API\credentials.json:/app/credentials.json" `
    -v "$(Get-Location)\SLMS.API\token.json:/app/token.json" `
    --name slms-api-container `
    slms-api

Write-Host "SLMS.API container is running on port 5279"
Write-Host "Access the API at: http://localhost:5279"