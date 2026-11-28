using System;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Diagnostics;

namespace MinecraftServerHelferWPF
{
    public partial class MainWindow
    {
        private static readonly HttpClient client = new HttpClient();
        private string? pfad;

        public MainWindow()
        {
            InitializeComponent();

            client.DefaultRequestHeaders.UserAgent.ParseAdd("Minecraft-Server-Helfer/2.0 (https://github.com/philipgamer/Minecraft-Server-helfer)");

            Loaded += async (s, e) => await LadeVersionenAsync();
        }

        private async Task LadeVersionenAsync()
        {
            try
            {
                TxtStatus.Text = "Lade Versionen...";
                string jsonInfo = await client.GetStringAsync("https://fill.papermc.io/v3/projects/paper");

                using (JsonDocument doc = JsonDocument.Parse(jsonInfo))
                {
                    JsonElement versionsObj = doc.RootElement.GetProperty("versions");
                    foreach (JsonProperty gruppe in versionsObj.EnumerateObject())
                    {
                        foreach (JsonElement version in gruppe.Value.EnumerateArray())
                        {
                            ComboVersion.Items.Add(version.GetString());
                        }
                    }
                }
                if (ComboVersion.Items.Count > 0) ComboVersion.SelectedIndex = 0;
                TxtStatus.Text = "Bereit";
            }
            catch
            {
                ComboVersion.Items.Add("Keine Verbindung");
                ComboVersion.SelectedIndex = 0;
                TxtStatus.Text = "Fehler beim Laden der Versionen";
            }
        }

        private async void BtnErstellen_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var gcInfo = GC.GetGCMemoryInfo();
                double totalRamGB = gcInfo.TotalAvailableMemoryBytes / 1024.0 / 1024.0 / 1024.0;

                if (totalRamGB < 8.0)
                {
                    MessageBox.Show("Fehler: Dein PC hat zu wenig RAM für einen Minecraft-Server!\nMindestens 8 GB werden empfohlen.", "Zu wenig RAM", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                string serverName = TxtServerName.Text;
                if (string.IsNullOrWhiteSpace(serverName))
                {
                    MessageBox.Show("Bitte gib einen Namen für deinen Server ein!", "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                BtnErstellen.IsEnabled = false;
                ProgressBar.Visibility = Visibility.Visible;

                pfad = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), serverName);
                Directory.CreateDirectory(pfad);
                await File.WriteAllTextAsync(Path.Combine(pfad, "eula.txt"), "eula=true");

                string ram = ComboRam.Text.Replace("GB", "").Trim();
                string batchInhalt = $"@echo off\ntitle {serverName}\njava -Xms{ram}G -Xmx{ram}G -jar paper.jar nogui\npause";
                await File.WriteAllTextAsync(Path.Combine(pfad, "start.bat"), batchInhalt);

                string aktuelleVersion = ComboVersion.SelectedItem?.ToString() ?? "1.20.4";
                TxtStatus.Text = $"Suche neuesten Build für {aktuelleVersion}...";

                string buildInfo = await client.GetStringAsync($"https://fill.papermc.io/v3/projects/paper/versions/{aktuelleVersion}/builds");
                string? downloadUrl = null;

                using (JsonDocument buildDoc = JsonDocument.Parse(buildInfo))
                {
                    foreach (JsonElement build in buildDoc.RootElement.EnumerateArray())
                    {
                        if (build.GetProperty("channel").GetString() == "STABLE")
                        {
                            downloadUrl = build.GetProperty("downloads").GetProperty("server:default").GetProperty("url").GetString();
                            break;
                        }
                    }
                }

                if (downloadUrl == null)
                {
                    MessageBox.Show("Kein stabiler Build für diese Version gefunden!", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                TxtStatus.Text = "Lade paper.jar herunter...";
                string zielPfad = Path.Combine(pfad, "paper.jar");

                using (var response = await client.GetAsync(downloadUrl, HttpCompletionOption.ResponseHeadersRead))
                {
                    response.EnsureSuccessStatusCode();
                    var totalBytes = response.Content.Headers.ContentLength ?? -1L;
                    var totalRead = 0L;

                    using (var contentStream = await response.Content.ReadAsStreamAsync())
                    using (var fileStream = new FileStream(zielPfad, FileMode.Create, FileAccess.Write, FileShare.None, 8192, true))
                    {
                        var buffer = new byte[8192];
                        var isMoreToRead = true;

                        do
                        {
                            var read = await contentStream.ReadAsync(buffer, 0, buffer.Length);
                            if (read == 0) isMoreToRead = false;
                            else
                            {
                                await fileStream.WriteAsync(buffer, 0, read);
                                totalRead += read;

                                if (totalBytes != -1)
                                {
                                    ProgressBar.Value = (double)totalRead / totalBytes * 100;
                                }
                            }
                        } while (isMoreToRead);
                    }
                }

                TxtStatus.Text = "Fertig! Server bereit.";
                ProgressBar.Value = 100;
                MessageBox.Show("Fertig, dein Server ist bereit! Starte ihn über die start.bat.", "Erfolg", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler: " + ex.Message, "Ups!", MessageBoxButton.OK, MessageBoxImage.Error);
                TxtStatus.Text = "Fehler aufgetreten";
                ProgressBar.Visibility = Visibility.Collapsed;
            }
            finally
            {
                BtnErstellen.IsEnabled = true;
            }
        }

        private void Link_Click(object sender, RoutedEventArgs e)
        {
            Process.Start(new ProcessStartInfo("https://github.com/philipgamer/Minecraft-Server-helfer?tab=MIT-1-ov-file") { UseShellExecute = true });
        }
    }
}