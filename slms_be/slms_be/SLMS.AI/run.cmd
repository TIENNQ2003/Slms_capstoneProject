@echo off
:: Build the Docker image
docker build -t slms-ai .

:: Create necessary directories if they don't exist
if not exist ".\models" mkdir ".\models"
if not exist ".\configs" mkdir ".\configs"

:: Copy default config if not exists
if not exist ".\configs\model-config.json" (
    echo Creating default model-config.json...
    echo { > ".\configs\model-config.json"
    echo     "modelSettings": { >> ".\configs\model-config.json"
    echo         "defaultModel": "default-model.h5", >> ".\configs\model-config.json"
    echo         "cacheEnabled": true >> ".\configs\model-config.json"
    echo     }, >> ".\configs\model-config.json"
    echo     "trainingParameters": { >> ".\configs\model-config.json"
    echo         "batchSize": 32, >> ".\configs\model-config.json"
    echo         "epochs": 10 >> ".\configs\model-config.json"
    echo     } >> ".\configs\model-config.json"
    echo } >> ".\configs\model-config.json"
)

:: Run the container with volume mounts
docker run -d ^
    -p 5072:5072 ^
    -v "%cd%\models:/app/models" ^
    -v "%cd%\configs:/app/configs" ^
    --name slms-ai-container ^
    slms-ai

echo SLMS.AI container is running on port 5072
echo Models directory: %cd%\models
echo Configs directory: %cd%\configs