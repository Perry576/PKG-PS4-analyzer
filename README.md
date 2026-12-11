# PS4 PKG Analyzer (WPF / .NET 8)

## Requisitos
- Windows 10/11
- .NET 8 SDK  https://dotnet.microsoft.com/download/dotnet/8.0
  (Visual Studio 2022 con la carga de trabajo "Desarrollo de escritorio con .NET" también sirve)

## Ejecutar
    dotnet run

## Generar el .exe
    dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true

El ejecutable queda en `bin\Release\net8.0-windows\win-x64\publish\PS4PkgAnalyzer.exe`.
(Con `--self-contained true` no necesita tener .NET instalado, pero pesa más.)

## Personalizar los créditos
Edita `AppInfo.cs` (autor, contacto, año y lista de créditos).
