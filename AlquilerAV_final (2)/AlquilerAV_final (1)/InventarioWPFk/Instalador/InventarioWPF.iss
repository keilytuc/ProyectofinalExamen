; Instalador hecho con Inno Setup (https://jrsoftware.org/isinfo.php)
; Pasos:
;   1. Ejecutar publicar.bat (crea la carpeta publish)
;   2. Abrir este archivo con Inno Setup y presionar Compilar
;   3. El instalador queda en Instalador\Salida\InstalarAlquilerAV.exe

#define Nombre "Alquiler de Equipos AV Catracho"
#define Version "1.0"
#define Exe "InventarioWPF.exe"

[Setup]
AppId={{6B2C3F2E-4C1A-4E7B-9A0E-3D8F1A2B5C77}
AppName={#Nombre}
AppVersion={#Version}
AppPublisher=AudioVisual Catracho
DefaultDirName={autopf}\AlquilerAV
DefaultGroupName=AudioVisual Catracho
OutputDir=Salida
OutputBaseFilename=InstalarAlquilerAV
Compression=lzma2
SolidCompression=yes
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
WizardStyle=modern
; se instala para el usuario actual, asi se puede editar appsettings.json sin ser administrador
PrivilegesRequired=lowest

[Languages]
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl"

[Tasks]
Name: "escritorio"; Description: "Crear acceso directo en el escritorio"; GroupDescription: "Accesos directos:"

[Files]
Source: "..\publish\*"; DestDir: "{app}"; Excludes: "appsettings.json"; Flags: ignoreversion recursesubdirs createallsubdirs
; la configuracion de la base no se reemplaza si ya existe
Source: "..\publish\appsettings.json"; DestDir: "{app}"; Flags: onlyifdoesntexist uninsneveruninstall

[Icons]
Name: "{group}\{#Nombre}"; Filename: "{app}\{#Exe}"
Name: "{group}\Configurar base de datos (appsettings.json)"; Filename: "notepad.exe"; Parameters: """{app}\appsettings.json"""
Name: "{group}\Desinstalar"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#Nombre}"; Filename: "{app}\{#Exe}"; Tasks: escritorio

[Run]
Filename: "{app}\{#Exe}"; Description: "Abrir la aplicación"; Flags: nowait postinstall skipifsilent

[Messages]
spanish.FinishedLabel=La aplicación se instaló. Requisito: SQL Server Express LocalDB. Si no está instalado, la aplicación mostrará cómo configurarlo.
