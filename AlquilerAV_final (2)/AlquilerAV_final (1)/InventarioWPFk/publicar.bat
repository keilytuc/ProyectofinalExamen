@echo off
REM Publica la aplicacion en la carpeta "publish" (incluye .NET, no hay que instalarlo en el otro equipo)
dotnet publish InventarioWPF\InventarioWPF.csproj -c Release -r win-x64 --self-contained true -o publish
echo.
echo Listo. La aplicacion quedo en la carpeta publish.
echo Para crear el instalador abra Instalador\InventarioWPF.iss con Inno Setup y presione Compilar.
pause
