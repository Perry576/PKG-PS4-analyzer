namespace PS4PkgAnalyzer;

/// <summary>creditos.</summary>
public static class AppInfo
{
    public const string Name = "PS4 PKG Analyzer";
    public const string Version = "1.0.0";
    public const string Author = "perry";          // 
    public const string Contact = "visita mi canal de youtube:http://www.youtube.com/@Perryhw";       // 
    public const string Year = "2027";

    public static readonly (string Role, string Name)[] Credits =
    {
        ("Desarrollo", Author),
        ("Documentación del formato PKG / SFO", "Comunidad PS Dev Wiki"),
    };

    public const string WikiUrl = "https://www.psdevwiki.com/ps4/PKG_files";
    public const string Disclaimer =
        "Esta herramienta solo lee metadatos (cabecera y PARAM.SFO) de archivos PKG. " +
        "No está afiliada ni respaldada por Sony Interactive Entertainment. " +
        "PlayStation y PS4 son marcas registradas de sus respectivos propietarios.";
}
