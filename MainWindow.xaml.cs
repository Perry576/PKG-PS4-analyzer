using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;

namespace PS4PkgAnalyzer;

public partial class MainWindow : Window
{
    readonly List<PkgInfo> items = new();

    public MainWindow()
    {
        InitializeComponent();
        FooterText.Text = $"{AppInfo.Name} v{AppInfo.Version} · por {AppInfo.Author}";
        Refresh();
    }

    // ------------------------------------------------------------ carga
    void AddFiles_Click(object s, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog { Multiselect = true, Filter = "PKG de PS4 (*.pkg)|*.pkg|Todos|*.*" };
        if (dlg.ShowDialog() == true) Load(dlg.FileNames);
    }

    void AddFolder_Click(object s, RoutedEventArgs e)
    {
        var dlg = new OpenFolderDialog();
        if (dlg.ShowDialog() == true) Load(new[] { dlg.FolderName });
    }

    void Window_Drop(object s, DragEventArgs e)
    {
        if (e.Data.GetData(DataFormats.FileDrop) is string[] paths) Load(paths);
    }

    void Load(IEnumerable<string> paths)
    {
        var files = new List<string>();
        foreach (var p in paths)
        {
            if (Directory.Exists(p))
                files.AddRange(Directory.EnumerateFiles(p, "*.pkg", SearchOption.AllDirectories));
            else if (File.Exists(p))
                files.Add(p);
        }

        var errors = new List<string>();
        var known = items.Select(i => i.Path).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var f in files)
        {
            if (known.Contains(f)) continue;
            try { items.Add(PkgParser.Analyze(f)); }
            catch (Exception ex) { errors.Add($"{System.IO.Path.GetFileName(f)}: {ex.Message}"); }
        }
        Refresh();

        if (errors.Count > 0)
            MessageBox.Show(string.Join("\n", errors.Take(15)), "Algunos archivos no se pudieron leer",
                MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    // ---------------------------------------------------------- análisis
    static int? ParseFw(string text)
    {
        var parts = text.Trim().Replace(',', '.').Split('.');
        if (!int.TryParse(parts[0], out int major)) return null;
        int minor = 0;
        if (parts.Length > 1 && parts[1].Length > 0)
        {
            if (!int.TryParse(parts[1].PadRight(2, '0')[..2], out minor)) return null;
        }
        return major * 100 + minor;
    }

    void Refresh()
    {
        int? cfw = ParseFw(FwBox.Text);

        foreach (var it in items)
        {
            it.Status = "ok";
            if (it.FwReq == 0) { it.Compat = "Desconocida"; it.Status = "warn"; }
            else if (cfw == null) { it.Compat = "—"; it.Status = "warn"; }
            else if (it.FwReq <= cfw) it.Compat = "Compatible";
            else { it.Compat = $"Requiere FW {it.FwText}+"; it.Status = "bad"; }

            var notes = new List<string>();
            var bases = items.Where(g => g.Type == "Juego" && g.TitleId == it.TitleId).ToList();

            if (it.Type == "Actualización")
            {
                if (bases.Count == 0)
                {
                    notes.Add("Falta el juego base");
                    if (it.Status != "bad") it.Status = "warn";
                }
                else if (it.AppVer != "" && string.CompareOrdinal(it.AppVer, bases[0].AppVer) <= 0)
                    notes.Add($"No supera la versión base ({bases[0].AppVer})");
            }
            else if (it.Type == "DLC")
            {
                if (bases.Count == 0)
                {
                    notes.Add("Falta el juego base");
                    if (it.Status != "bad") it.Status = "warn";
                }
                else notes.Add("Juego base presente");
            }
            it.Notes = string.Join("; ", notes);
        }

        Table.ItemsSource = null;
        Table.ItemsSource = items;

        StatTotal.Text = items.Count.ToString();
        StatGames.Text = items.Count(i => i.Type == "Juego").ToString();
        StatUpdates.Text = items.Count(i => i.Type == "Actualización").ToString();
        StatDlc.Text = items.Count(i => i.Type == "DLC").ToString();
        StatBad.Text = items.Count(i => i.Status == "bad").ToString();

        StatusText.Text = cfw == null
            ? "Firmware inválido."
            : items.Count == 0 ? "Listo" : $"{items.Count} archivo(s) analizado(s) · firmware de consola {cfw / 100}.{cfw % 100:00}";
    }

    // ----------------------------------------------------------- acciones
    void Apply_Click(object s, RoutedEventArgs e) => Refresh();

    void FwBox_KeyDown(object s, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) Refresh();
    }

    void Clear_Click(object s, RoutedEventArgs e)
    {
        items.Clear();
        Refresh();
    }

    void Export_Click(object s, RoutedEventArgs e)
    {
        if (items.Count == 0) return;
        var dlg = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = "analisis_pkg.csv" };
        if (dlg.ShowDialog() != true) return;

        static string Q(string v) => "\"" + v.Replace("\"", "\"\"") + "\"";
        var sb = new StringBuilder();
        sb.AppendLine("Archivo,Tipo,Título,Title ID,Versión,FW requerido,Compatibilidad,Notas,Tamaño");
        foreach (var i in items)
            sb.AppendLine(string.Join(",", new[]
            {
                Q(i.File), Q(i.Type), Q(i.Title), Q(i.TitleId), Q(i.VerText),
                Q(i.FwText), Q(i.Compat), Q(i.Notes), Q(i.SizeText)
            }));
        File.WriteAllText(dlg.FileName, sb.ToString(), new UTF8Encoding(true));
        StatusText.Text = $"Exportado a {dlg.FileName}";
    }

    void About_Click(object s, RoutedEventArgs e) =>
        new AboutWindow { Owner = this }.ShowDialog();
}
