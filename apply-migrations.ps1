# Apply EF Core migrations script for this solution
# Usage: Open PowerShell in the repository root and run: .\apply-migrations.ps1

param(
    [string]$Project = "JOKESWEBAPP",
    [string]$StartupProject = "JOKESWEBAPP"
)

Write-Host "Ensuring dotnet-ef global tool is available..."
$ef = dotnet tool list -g | Select-String "dotnet-ef"
if (-not $ef) {
    Write-Host "dotnet-ef not found globally. Installing... (requires internet)"
    dotnet tool install --global dotnet-ef
}

Write-Host "Restoring packages..."
dotnet restore

Write-Host "Applying migrations to database using project '$Project' and startup project '$StartupProject'..."
# Adjust these arguments if your project path differs
dotnet ef database update --project $Project --startup-project $StartupProject

if ($LASTEXITCODE -eq 0) {
    Write-Host "Migrations applied successfully."
} else {
    Write-Host "dotnet ef exited with code $LASTEXITCODE. Check output above for errors."
}
