using System.IO;
using System.Text;
using System.Windows;
using Microsoft.Win32;

namespace VAGDiagnosticDesktop;
public partial class MainWindow : Window
{
    public MainWindow() { InitializeComponent(); }
    private void Scan_Click(object sender, RoutedEventArgs e)
    {
        var sb = new StringBuilder();
        var found = 0;
        try
        {
            foreach (var view in new[] { RegistryView.Registry32, RegistryView.Registry64 })
            {
                sb.AppendLine($"[{view}]");
                using var root = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view);
                using var key = root.OpenSubKey(@"SOFTWARE\PassThruSupport.04.04");
                if (key is null) { sb.AppendLine("  Записи J2534 не найдены."); continue; }
                foreach (var entry in key.GetSubKeyNames())
                {
                    using var driver = key.OpenSubKey(entry);
                    var path = driver?.GetValue("FunctionLibrary")?.ToString();
                    sb.AppendLine($"  {entry}");
                    sb.AppendLine($"  Название: {driver?.GetValue("Name") ?? "неизвестно"}");
                    sb.AppendLine($"  DLL: {path ?? "не указана"}");
                    sb.AppendLine($"  Файл существует: {(path is not null && File.Exists(path) ? "да" : "нет")}");
                    sb.AppendLine();
                    found++;
                }
            }
            StatusText.Text = $"Найдено записей драйверов: {found}. Подключение к ЭБУ не выполнялось.";
        }
        catch (Exception ex) { sb.AppendLine($"Ошибка чтения реестра: {ex.Message}"); StatusText.Text = "Проверка завершилась с ошибкой."; }
        LogBox.Text = sb.ToString();
    }
    private void Save_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog { Filter = "Текстовый отчёт (*.txt)|*.txt", FileName = "vag-j2534-report.txt" };
        if (dialog.ShowDialog() == true)
        {
            try { File.WriteAllText(dialog.FileName, LogBox.Text, Encoding.UTF8); StatusText.Text = "Отчёт сохранён."; }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error); }
        }
    }
}