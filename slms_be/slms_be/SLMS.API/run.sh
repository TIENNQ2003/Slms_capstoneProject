#!/bin/bash

# Build the Docker image
docker build -t slms-api .

# Run the container with volume mounts for credentials
docker run -d \
    -p 5279:5279 \
    -v "$(pwd)/SLMS.API/credentials.json:/app/credentials.json" \
    -v "$(pwd)/SLMS.API/token.json:/app/token.json" \
    --name slms-api-container \
    slms-api

echo "SLMS.API container is running on port 5279"
echo "Access the API at: http://localhost:5279"