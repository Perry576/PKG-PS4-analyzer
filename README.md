# PKG-PS4-analyzer# PS4 PKG Analyzer

Aplicación de escritorio para Windows que lee los metadatos de archivos
PKG de PS4 y muestra si son juego, actualización o DLC, junto con su
Title ID, versión y firmware requerido.

## Características
- Arrastrar y soltar archivos o carpetas
- Detección de tipo: juego, actualización o DLC
- Comparación con el firmware de tu consola
- Aviso si falta el juego base de una actualización o DLC
- Exportación a CSV

## Requisitos
- Windows 10/11
- .NET 8 SDK (solo si lo vas a compilar)

## Compilar
```
dotnet run
dotnet publish -c Release
```

## Descarga
El `.exe` listo para usar está en la sección **Releases**.
Windows SmartScreen puede mostrar un aviso porque el programa no está
firmado: pulsa "Más información" y luego "Ejecutar de todas formas".

## Aviso
Esta herramienta solo lee metadatos (cabecera y PARAM.SFO). No descifra
ni modifica los archivos. No está afiliada a Sony Interactive
Entertainment. PlayStation y PS4 son marcas de sus propietarios.

## Licencia
MIT
