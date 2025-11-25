@echo off
start cmd /k "cd FE && npm run dev"
start cmd /k "cd StudyAssistant && dotnet run --launch-profile "Backend HTTPS"

