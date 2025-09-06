<#
.SYNOPSIS
Run SLMS.Crawler container with required configurations
#>

# Build the Docker image
docker build -t slms-crawler .

# Create data directory if it doesn't exist
New-Item -ItemType Directory -Force -Path ".\crawler-data"

# Run the container with volume mounts
docker run -d `
    -p 5036:5036 `
    -v "$(Get-Location)\crawler-data:/app/data" `
    -e "ASPNETCORE_ENVIRONMENT=Development" `
    -e "TZ=Asia/Ho_Chi_Minh" `
    --name slms-crawler-container `
    slms-crawler

Write-Host "SLMS.Crawler container is running on port 5036"
Write-Host "Data directory mounted at: $(Get-Location)\crawler-data"