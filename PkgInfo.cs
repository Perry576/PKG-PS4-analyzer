namespace PS4PkgAnalyzer;

public class PkgInfo
{
    public string Path { get; set; } = "";
    public string File { get; set; } = "";
    public string ContentId { get; set; } = "";
    public string Type { get; set; } = "";
    public string Title { get; set; } = "";
    public string TitleId { get; set; } = "";
    public string AppVer { get; set; } = "";
    public string Version { get; set; } = "";
    public int FwReq { get; set; }              // 505 = firmware 5.05, 0 = desconocido
    public double SizeGb { get; set; }

    public string Compat { get; set; } = "";
    public string Notes { get; set; } = "";
    public string Status { get; set; } = "ok";  // ok | warn | bad

    public string VerText => string.IsNullOrEmpty(AppVer) ? Version : AppVer;
    public string FwText => FwReq > 0 ? $"{FwReq / 100}.{FwReq % 100:00}" : "?";
    public string SizeText => $"{SizeGb:0.00} GB";
}
