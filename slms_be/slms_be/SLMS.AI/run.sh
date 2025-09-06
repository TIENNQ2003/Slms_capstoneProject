#!/bin/bash

# Build the Docker image
docker build -t slms-ai .

# Create necessary directories if they don't exist
mkdir -p ./models
mkdir -p ./configs

# Copy default config if not exists
if [ ! -f "./configs/model-config.json" ]; then
    echo "Creating default model-config.json..."
    cat > ./configs/model-config.json <<EOL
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
EOL
fi

# Run the container with volume mounts
docker run -d \
    -p 5072:5072 \
    -v "$(pwd)/models:/app/models" \
    -v "$(pwd)/configs:/app/configs" \
    --name slms-ai-container \
    slms-ai

echo "SLMS.AI container is running on port 5072"
echo "Models directory: $(pwd)/models"
echo "Configs directory: $(pwd)/configs"