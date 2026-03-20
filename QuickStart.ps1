# Quick Start Script for GeneratedWebApp

Write-Host "`n╔════════════════════════════════════════════════════════╗" -ForegroundColor Cyan
Write-Host "║   Generated Web Application - Quick Start             ║" -ForegroundColor Cyan
Write-Host "╚════════════════════════════════════════════════════════╝`n" -ForegroundColor Cyan

$projectPath = "C:\Projects\codeG-sfx-project\GeneratedWebApp"

Write-Host "📁 Project Location:" -ForegroundColor Yellow
Write-Host "   $projectPath`n" -ForegroundColor White

Write-Host "📋 What's Included:" -ForegroundColor Yellow
Get-ChildItem $projectPath -Recurse -File | Group-Object Extension | ForEach-Object {
    Write-Host "   $($_.Name): $($_.Count) file(s)" -ForegroundColor Gray
}

Write-Host "`n🚀 How to Use:`n" -ForegroundColor Yellow

Write-Host "   1. OPEN IN VISUAL STUDIO:" -ForegroundColor Cyan
Write-Host "      start GeneratedWebApp.sln`n" -ForegroundColor White

Write-Host "   2. RUN THE PROJECT:" -ForegroundColor Cyan
Write-Host "      - Press F5 in Visual Studio" -ForegroundColor White
Write-Host "      - Opens: http://localhost:50000/`n" -ForegroundColor White

Write-Host "   3. GENERATE CODE WITH codeG:" -ForegroundColor Cyan
Write-Host "      - Run codeG.exe (as Administrator)" -ForegroundColor White
Write-Host "      - Use it to generate ASP.NET pages" -ForegroundColor White
Write-Host "      - Files automatically added to this project`n" -ForegroundColor White

Write-Host "📚 Documentation:" -ForegroundColor Yellow
Write-Host "   See README.md for complete guide`n" -ForegroundColor White

Write-Host "═══════════════════════════════════════════════════════" -ForegroundColor Cyan
Write-Host "Do you want to open the project in Visual Studio now? (y/n): " -ForegroundColor Yellow -NoNewline
$response = Read-Host

if ($response -eq 'y' -or $response -eq 'Y') {
    Write-Host "`n🚀 Opening Visual Studio...`n" -ForegroundColor Green
    Start-Process "$projectPath\GeneratedWebApp.sln"
    Start-Sleep -Seconds 2
    Write-Host "✅ Visual Studio should be opening now!`n" -ForegroundColor Green
} else {
    Write-Host "`n💡 To open later, run:" -ForegroundColor Cyan
    Write-Host "   cd $projectPath" -ForegroundColor White
    Write-Host "   start GeneratedWebApp.sln`n" -ForegroundColor White
}

Write-Host "Press any key to exit..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
