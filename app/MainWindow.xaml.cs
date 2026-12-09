using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace DokumentPilot
{
    public partial class MainWindow : Window
    {
        private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(15) };
        private const string ProjectName = "documentpilot-v2";
        private readonly Dictionary<string, Dictionary<string, string>> _i18n = new()
        {
            ["EN"] = new() { ["Subtitle"] = "Personal AI Document Archive (Paperless-ngx + n8n + Telegram)", ["TabSetup"] = "1. Setup & Auto-Deploy", ["TabControl"] = "2. Control Center & Maintenance", ["Sec1"] = "Step 1: Local Administrator Account (for Paperless & n8n)", ["Username"] = "Username", ["Password"] = "Master Password (min. 8 chars, 1 uppercase, 1 digit)", ["Sec2"] = "Step 2: Telegram Integration", ["TgToken"] = "Telegram Bot Token (from @BotFather)", ["DetectTg"] = "Verify & Detect My ID", ["TgOwner"] = "Your Numeric Telegram User ID (send /start to your bot first, then click Detect)", ["Sec3"] = "Step 3: Google Gemini AI & Document OCR", ["GeminiKey"] = "Google Gemini API Key (Google AI Studio)", ["TestKey"] = "Test Key", ["OcrLang"] = "OCR Languages", ["InstallDir"] = "Installation Directory", ["Browse"] = "Change...", ["Deploy"] = "Deploy & Activate Everything Automatically", ["OpenPaperless"] = "Open Paperless-ngx (Port 38000)", ["OpenN8n"] = "Open n8n Automation (Port 35678)", ["OpenConsume"] = "Open Document Drop Folder (consume)", ["ExportDocs"] = "Backup / Export Documents", ["StartStack"] = "Start Services", ["StopStack"] = "Stop Services", ["RestartStack"] = "Restart Services" },
            ["DE"] = new() { ["Subtitle"] = "Persönliches KI-Dokumentenarchiv (Paperless-ngx + n8n + Telegram)", ["TabSetup"] = "1. Einrichtung & Auto-Installation", ["TabControl"] = "2. Kontrollzentrum & Wartung", ["Sec1"] = "Schritt 1: Lokales Administratorkonto (für Paperless & n8n)", ["Username"] = "Benutzername", ["Password"] = "Master-Passwort (min. 8 Zeichen, 1 Großbuchstabe, 1 Zahl)", ["Sec2"] = "Schritt 2: Telegram-Integration", ["TgToken"] = "Telegram Bot-Token (von @BotFather)", ["DetectTg"] = "Prüfen & ID erkennen", ["TgOwner"] = "Ihre numerische Telegram-ID (senden Sie zuerst /start an Ihren Bot)", ["Sec3"] = "Schritt 3: Google Gemini KI & Dokumenten-OCR", ["GeminiKey"] = "Google Gemini API-Schlüssel (Google AI Studio)", ["TestKey"] = "Key testen", ["OcrLang"] = "OCR-Sprachen", ["InstallDir"] = "Installationsverzeichnis", ["Browse"] = "Ändern...", ["Deploy"] = "Alles vollautomatisch installieren & aktivieren", ["OpenPaperless"] = "Paperless-ngx öffnen (Port 38000)", ["OpenN8n"] = "n8n Automatisierung öffnen (Port 35678)", ["OpenConsume"] = "Dokumenten-Eingangsordner öffnen (consume)", ["ExportDocs"] = "Dokumente sichern / exportieren", ["StartStack"] = "Dienste starten", ["StopStack"] = "Dienste stoppen", ["RestartStack"] = "Dienste neu starten" },
            ["RU"] = new() { ["Subtitle"] = "Личный ИИ-архив документов (Paperless-ngx + n8n + Telegram)", ["TabSetup"] = "1. Установка и автонастройка", ["TabControl"] = "2. Панель управления", ["Sec1"] = "Шаг 1: Локальный аккаунт администратора (для Paperless и n8n)", ["Username"] = "Имя пользователя (логин)", ["Password"] = "Мастер-пароль (мин. 8 символов, 1 заглавная, 1 цифра)", ["Sec2"] = "Шаг 2: Интеграция с Telegram", ["TgToken"] = "Токен Telegram-бота (от @BotFather)", ["DetectTg"] = "Проверить и найти мой ID", ["TgOwner"] = "Ваш числовой Telegram ID (сначала напишите /start боту, затем нажмите кнопку)", ["Sec3"] = "Шаг 3: Google Gemini ИИ и распознавание текста (OCR)", ["GeminiKey"] = "API-ключ Google Gemini (Google AI Studio)", ["TestKey"] = "Проверить ключ", ["OcrLang"] = "Языки распознавания (OCR)", ["InstallDir"] = "Папка установки", ["Browse"] = "Изменить...", ["Deploy"] = "Установить и запустить всё автоматически", ["OpenPaperless"] = "Открыть Paperless-ngx (Порт 38000)", ["OpenN8n"] = "Открыть n8n (Порт 35678)", ["OpenConsume"] = "Открыть папку загрузки PDF (consume)", ["ExportDocs"] = "Сделать резервную копию документов", ["StartStack"] = "Запустить сервисы", ["StopStack"] = "Остановить сервисы", ["RestartStack"] = "Перезапустить сервисы" }
        };
        public MainWindow() { InitializeComponent(); InputInstallDir.Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DokumentPilot"); ApplyLanguage("RU"); }
        private void OnLanguageClick(object sender, RoutedEventArgs e) { if (sender is Button btn && btn.Tag is string lang) ApplyLanguage(lang); }
        private void ApplyLanguage(string lang) { var t = _i18n[lang]; TxtSubtitle.Text = t["Subtitle"]; TabSetup.Header = t["TabSetup"]; TabControl.Header = t["TabControl"]; LblSec1.Text = t["Sec1"]; LblUsername.Text = t["Username"]; LblPassword.Text = t["Password"]; LblSec2.Text = t["Sec2"]; LblTgToken.Text = t["TgToken"]; BtnDetectTg.Content = t["DetectTg"]; LblTgOwner.Text = t["TgOwner"]; LblSec3.Text = t["Sec3"]; LblGeminiKey.Text = t["GeminiKey"]; BtnVerifyGemini.Content = t["TestKey"]; LblOcrLang.Text = t["OcrLang"]; LblInstallDir.Text = t["InstallDir"]; BtnBrowseDir.Content = t["Browse"]; BtnDeploy.Content = t["Deploy"]; BtnOpenPaperless.Content = t["OpenPaperless"]; BtnOpenN8n.Content = t["OpenN8n"]; BtnOpenConsume.Content = t["OpenConsume"]; BtnExportDocs.Content = t["ExportDocs"]; BtnStartStack.Content = t["StartStack"]; BtnStopStack.Content = t["StopStack"]; BtnRestartStack.Content = t["RestartStack"]; }
        private void Log(string message) => Dispatcher.Invoke(() => { TxtLog.AppendText($"\n[{DateTime.Now:HH:mm:ss}] {message}"); TxtLog.ScrollToEnd(); });
        private void SetProgress(int value) => Dispatcher.Invoke(() => DeployProgress.Value = value);
        private void OnBrowseDirClick(object sender, RoutedEventArgs e) { var d = new OpenFolderDialog { InitialDirectory = InputInstallDir.Text }; if (d.ShowDialog() == true) InputInstallDir.Text = d.FolderName; }
        private async void OnDetectTelegramIdClick(object sender, RoutedEventArgs e)
        {
            var token = InputTgToken.Text.Trim(); if (string.IsNullOrEmpty(token)) return;
            try {
                BtnDetectTg.IsEnabled = false;
                var meRes = await _http.GetStringAsync($"https://api.telegram.org/bot{token}/getMe");
                using var meDoc = JsonDocument.Parse(meRes);
                var botUsername = meDoc.RootElement.GetProperty("result").GetProperty("username").GetString();
                await _http.GetAsync($"https://api.telegram.org/bot{token}/deleteWebhook");
                var updRes = await _http.GetStringAsync($"https://api.telegram.org/bot{token}/getUpdates");
                using var updDoc = JsonDocument.Parse(updRes);
                long? detectedId = null;
                foreach (var item in updDoc.RootElement.GetProperty("result").EnumerateArray())
                    if (item.TryGetProperty("message", out var msg) && msg.TryGetProperty("from", out var from) && from.TryGetProperty("id", out var idProp)) detectedId = idProp.GetInt64();
                if (detectedId.HasValue) { InputTgOwnerId.Text = detectedId.Value.ToString(); MessageBox.Show($"Bot @{botUsername} OK! ID: {detectedId.Value}"); }
                else MessageBox.Show($"Bot @{botUsername} OK! Send /start to it in Telegram and click again.");
            } catch (Exception ex) { MessageBox.Show(ex.Message); } finally { BtnDetectTg.IsEnabled = true; }
        }
        private async void OnVerifyGeminiClick(object sender, RoutedEventArgs e)
        {
            var key = InputGeminiKey.Text.Trim(); if (string.IsNullOrEmpty(key)) return;
            try { BtnVerifyGemini.IsEnabled = false; var res = await _http.GetAsync($"https://generativelanguage.googleapis.com/v1beta/models?key={key}"); MessageBox.Show(res.IsSuccessStatusCode ? "Gemini API Key is valid!" : $"Error: {(int)res.StatusCode}"); }
            catch (Exception ex) { MessageBox.Show(ex.Message); } finally { BtnVerifyGemini.IsEnabled = true; }
        }
        private async void OnDeployClick(object sender, RoutedEventArgs e)
        {
            var user = InputUsername.Text.Trim(); var pass = InputPassword.Password; var tgToken = InputTgToken.Text.Trim(); var tgOwner = InputTgOwnerId.Text.Trim(); var geminiKey = InputGeminiKey.Text.Trim();
            var ocrLang = (ComboOcr.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "deu+rus+eng"; var installDir = InputInstallDir.Text.Trim();
            if (string.IsNullOrWhiteSpace(user) || pass.Length < 8 || !pass.Any(char.IsUpper) || !pass.Any(char.IsDigit) || string.IsNullOrWhiteSpace(tgToken) || !long.TryParse(tgOwner, out _) || string.IsNullOrWhiteSpace(geminiKey)) { MessageBox.Show("Check all fields (Password needs 8+ chars, 1 uppercase, 1 digit)."); return; }
            BtnDeploy.IsEnabled = false; TxtLog.Clear(); SetProgress(5);
            try {
                Log("Checking Docker..."); await EnsureDockerRunningAsync(); SetProgress(20);
                Directory.CreateDirectory(Path.Combine(installDir, "consume")); Directory.CreateDirectory(Path.Combine(installDir, "export")); Directory.CreateDirectory(Path.Combine(installDir, "workflows"));
                File.WriteAllText(Path.Combine(installDir, "docker-compose.yml"), ReadEmbeddedResource("DokumentPilot.Templates.docker-compose.yml"), new UTF8Encoding(false));
                var rawWorkflow = ReadEmbeddedResource("DokumentPilot.Templates.documentpilot.json"); SetProgress(30);
                var envPath = Path.Combine(installDir, ".env");
                if (!File.Exists(envPath)) await File.WriteAllLinesAsync(envPath, new[] { $"DB_PASSWORD={GenerateHexSecret(24)}", $"PAPERLESS_SECRET={GenerateHexSecret(32)}", $"N8N_KEY={GenerateHexSecret(32)}", $"ADMIN_USER={user}", $"ADMIN_PASSWORD={pass}", $"OCR_LANGUAGE={ocrLang}", "WEBHOOK_URL=http://localhost:35678/" }, Encoding.ASCII);
                Log("Starting containers..."); await RunProcessAsync("docker", $"compose -p {ProjectName} up -d", installDir); SetProgress(65);
                Log("Waiting for APIs..."); await WaitForUrlAsync("http://localhost:35678/healthz"); await WaitForUrlAsync("http://localhost:38000/"); SetProgress(75);
                Log("Setting up n8n owner..."); await SetupN8nOwnerAsync(user, pass); SetProgress(80);
                Log("Getting Paperless token..."); var paperlessToken = await GetPaperlessTokenAsync(user, pass); SetProgress(85);
                Log("Importing workflow..."); await ImportAndActivateWorkflowAsync(installDir, rawWorkflow, tgToken, tgOwner, geminiKey, paperlessToken); SetProgress(95);
                await RunProcessAsync("docker", $"compose -p {ProjectName} restart n8n", installDir); SetProgress(100);
                Log("DONE! Bot is active."); MessageBox.Show("Ready! Your Telegram bot is active."); MainTabs.SelectedIndex = 1;
            } catch (Exception ex) { Log($"ERROR: {ex.Message}"); MessageBox.Show(ex.Message); } finally { BtnDeploy.IsEnabled = true; }
        }
        private async Task EnsureDockerRunningAsync()
        {
            try { await RunProcessAsync("docker", "info --format '{{.ServerVersion}}'", Environment.CurrentDirectory); }
            catch {
                var p = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Docker", "Docker", "Docker Desktop.exe");
                if (!File.Exists(p)) throw new Exception("Install Docker Desktop first.");
                Process.Start(new ProcessStartInfo(p) { UseShellExecute = true });
                for (int i = 0; i < 40; i++) { await Task.Delay(3000); try { await RunProcessAsync("docker", "info --format '{{.ServerVersion}}'", Environment.CurrentDirectory); return; } catch { } }
                throw new Exception("Docker timeout.");
            }
        }
        private async Task WaitForUrlAsync(string url) { for (int i = 0; i < 90; i++) { try { if ((int)(await _http.GetAsync(url)).StatusCode < 500) return; } catch { } await Task.Delay(2000); } throw new Exception($"Timeout: {url}"); }
        private async Task SetupN8nOwnerAsync(string u, string p) { await _http.PostAsync("http://localhost:35678/rest/owner/setup", new StringContent(JsonSerializer.Serialize(new { email = $"{u}@dokumentpilot.local", firstName = u, lastName = "Admin", password = p }), Encoding.UTF8, "application/json")); }
        private async Task<string> GetPaperlessTokenAsync(string u, string p) { for (int i = 0; i < 15; i++) { var r = await _http.PostAsync("http://localhost:38000/api/token/", new StringContent(JsonSerializer.Serialize(new { username = u, password = p }), Encoding.UTF8, "application/json")); if (r.IsSuccessStatusCode) return JsonDocument.Parse(await r.Content.ReadAsStringAsync()).RootElement.GetProperty("token").GetString()!; await Task.Delay(2000); } throw new Exception("Paperless token failed."); }
        private async Task ImportAndActivateWorkflowAsync(string dir, string raw, string tgToken, string tgOwner, string geminiKey, string pToken)
        {
            var tgId = Guid.NewGuid().ToString("N"); var gId = Guid.NewGuid().ToString("N"); var hId = Guid.NewGuid().ToString("N");
            var creds = new object[] { new { id = tgId, name = "DP TG", type = "telegramApi", data = new { accessToken = tgToken } }, new { id = gId, name = "DP Gemini", type = "googlePalmApi", data = new { apiKey = geminiKey } }, new { id = hId, name = "DP Paperless", type = "httpHeaderAuth", data = new { name = "Authorization", value = $"Token {pToken}" } } };
            var wf = JsonNode.Parse(raw)!.AsObject(); wf["id"] = "dokumentpilot-main-workflow"; wf["active"] = true;
            foreach (var n in wf["nodes"]!.AsArray()) {
                var o = n!.AsObject(); var t = o["type"]?.GetValue<string>() ?? ""; var nm = o["name"]?.GetValue<string>() ?? "";
                if (t.Contains("telegram")) o["credentials"] = new JsonObject { ["telegramApi"] = new JsonObject { ["id"] = tgId, ["name"] = "DP TG" } };
                else if (t.Contains("Gemini")) { o["credentials"] = new JsonObject { ["googlePalmApi"] = new JsonObject { ["id"] = gId, ["name"] = "DP Gemini" } }; var pr = o["parameters"]?.AsObject(); if (pr != null && pr.ContainsKey("modelName")) pr["modelName"] = "models/gemini-2.5-flash-lite"; }
                else if (t.Contains("httpRequest")) o["credentials"] = new JsonObject { ["httpHeaderAuth"] = new JsonObject { ["id"] = hId, ["name"] = "DP Paperless" } };
                if (nm == "Authorize owner") { var pr = o["parameters"]!.AsObject(); pr["jsCode"] = pr["jsCode"]!.GetValue<string>().Replace("REPLACE_WITH_NUMERIC_TELEGRAM_USER_ID", tgOwner); }
            }
            var cf = Path.Combine(dir, "workflows", "creds.tmp.json"); var wff = Path.Combine(dir, "workflows", "workflow.tmp.json");
            try {
                await File.WriteAllTextAsync(cf, JsonSerializer.Serialize(creds), new UTF8Encoding(false)); await File.WriteAllTextAsync(wff, wf.ToJsonString(), new UTF8Encoding(false));
                await RunProcessAsync("docker", $"compose -p {ProjectName} exec -T n8n n8n import:credentials --input=/templates/creds.tmp.json", dir);
                await RunProcessAsync("docker", $"compose -p {ProjectName} exec -T n8n n8n import:workflow --input=/templates/workflow.tmp.json", dir);
                await RunProcessAsync("docker", $"compose -p {ProjectName} exec -T n8n n8n update:workflow --id=dokumentpilot-main-workflow --active=true", dir);
            } finally { if (File.Exists(cf)) File.Delete(cf); if (File.Exists(wff)) File.Delete(wff); }
        }
        private static async Task RunProcessAsync(string f, string a, string d) { using var p = Process.Start(new ProcessStartInfo(f, a) { WorkingDirectory = d, RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false, CreateNoWindow = true })!; var o = await p.StandardOutput.ReadToEndAsync(); var e = await p.StandardError.ReadToEndAsync(); await p.WaitForExitAsync(); if (p.ExitCode != 0) throw new Exception($"{e} {o}"); }
        private static string GenerateHexSecret(int b) => Convert.ToHexString(RandomNumberGenerator.GetBytes(b)).ToLowerInvariant();
        private static string ReadEmbeddedResource(string r) { using var s = Assembly.GetExecutingAssembly().GetManifestResourceStream(r)!; using var rd = new StreamReader(s, Encoding.UTF8); return rd.ReadToEnd(); }
        private void OnOpenPaperless(object s, RoutedEventArgs e) => Process.Start(new ProcessStartInfo("http://localhost:38000") { UseShellExecute = true });
        private void OnOpenN8n(object s, RoutedEventArgs e) => Process.Start(new ProcessStartInfo("http://localhost:35678") { UseShellExecute = true });
        private void OnOpenConsume(object s, RoutedEventArgs e) { var p = Path.Combine(InputInstallDir.Text.Trim(), "consume"); if (Directory.Exists(p)) Process.Start(new ProcessStartInfo(p) { UseShellExecute = true }); }
        private async void OnExportBackup(object s, RoutedEventArgs e) { var d = InputInstallDir.Text.Trim(); var t = $"backup-{DateTime.Now:yyyyMMdd-HHmmss}"; Directory.CreateDirectory(Path.Combine(d, "export", t)); await RunProcessAsync("docker", $"compose -p {ProjectName} exec -T paperless document_exporter \"/usr/src/paperless/export/{t}\"", d); MessageBox.Show("Exported!"); }
        private async void OnStartStack(object s, RoutedEventArgs e) { await RunProcessAsync("docker", $"compose -p {ProjectName} up -d", InputInstallDir.Text.Trim()); MessageBox.Show("Started"); }
        private async void OnStopStack(object s, RoutedEventArgs e) { await RunProcessAsync("docker", $"compose -p {ProjectName} stop", InputInstallDir.Text.Trim()); MessageBox.Show("Stopped"); }
        private async void OnRestartStack(object s, RoutedEventArgs e) { await RunProcessAsync("docker", $"compose -p {ProjectName} restart", InputInstallDir.Text.Trim()); MessageBox.Show("Restarted"); }
    }
}
