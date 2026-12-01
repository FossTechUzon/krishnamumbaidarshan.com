@echo off
echo.
echo ===================================================
echo   Creating EF Core Migration and Updating Database
echo ===================================================
echo.
echo 1. Creating migration 'AddFAQFieldsAndMumbaiTravelFields'...
dotnet ef migrations add AddFAQFieldsAndMumbaiTravelFields
echo.
echo 2. Applying migration to the database...
dotnet ef database update
echo.
echo ===================================================
echo   Finished! Press any key to exit.
echo ===================================================
pause
