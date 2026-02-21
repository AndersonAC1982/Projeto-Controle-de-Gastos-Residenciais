@echo off
cd /d "%~dp0"
set ASPNETCORE_URLS=http://localhost:5191
start "" "http://localhost:5191"
"%~dp0GastosResidenciais.Api.exe"
