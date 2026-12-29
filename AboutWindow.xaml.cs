using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Navigation;

namespace PS4PkgAnalyzer;

public partial class AboutWindow : Window
{
    public AboutWindow()
    {
        InitializeComponent();
        NameText.Text = AppInfo.Name;
        VersionText.Text = $"Versión {AppInfo.Version} · © {AppInfo.Year}";
        CreditsList.ItemsSource = AppInfo.Credits.Select(c => new { c.Role, c.Name }).ToList();
        ContactText.Text = string.IsNullOrWhiteSpace(AppInfo.Contact) ? "" : $"Contacto: {AppInfo.Contact}";
        DisclaimerText.Text = AppInfo.Disclaimer;
    }

    void Link_Navigate(object s, RequestNavigateEventArgs e)
    {
        Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
        e.Handled = true;
    }

    void Close_Click(object s, RoutedEventArgs e) => Close();
}
