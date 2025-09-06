<#
.SYNOPSIS
Run SLMS.AI container with required configurations
#>

# Build the Docker image
docker build -t slms-ai .

# Create necessary directories if they don't exist
New-Item -ItemType Directory -Force -Path ".\models"
New-Item -ItemType Directory -Force -Path ".\configs"

# Copy default config if not exists
if (-not (Test-Path ".\configs\model-config.json")) {
    Write-Host "Creating default model-config.json..."
    @"
{
    "modelSettings": {
        "defaultModel": "default-model.h5",
        "cacheEnabled": true
    },
    "trainingParameters": {
        "batchSize": 32,
        "epochs": 10
    }
}
"@ | Out-File -FilePath ".\configs\model-config.json" -Encoding utf8
}

# Run the container with volume mounts
docker run -d `
    -p 5072:5072 `
    -v "$(Get-Location)\models:/app/models" `
    -v "$(Get-Location)\configs:/app/configs" `
    --name slms-ai-container `
    slms-ai

Write-Host "SLMS.AI container is running on port 5072"
Write-Host "Models directory: $(Get-Location)\models"
Write-Host "Configs directory: $(Get-Location)\configs"