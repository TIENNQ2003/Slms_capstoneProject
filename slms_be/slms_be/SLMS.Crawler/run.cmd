@echo off
:: Build the Docker image
docker build -t slms-crawler .

:: Create data directory if it doesn't exist
if not exist ".\crawler-data" mkdir ".\crawler-data"

:: Run the container with volume mounts
docker run -d ^
    -p 5036:5036 ^
    -v "%cd%\crawler-data:/app/data" ^
    -e "ASPNETCORE_ENVIRONMENT=Development" ^
    -e "TZ=Asia/Ho_Chi_Minh" ^
    --name slms-crawler-container ^
    slms-crawler

echo SLMS.Crawler container is running on port 5036
echo Data directory mounted at: %cd%\crawler-data