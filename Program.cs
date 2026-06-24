using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text.Json;
using WindowPlaylist;
using WindowPlaylist.Drivers;

var configText = File.ReadAllText("C:\\Users\\antonyjim\\source\\repos\\WindowPlaylist\\appsettings.json");

var config = JsonSerializer.Deserialize<ShowConfig>(
    configText,
    new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true
    }) ?? throw new InvalidOperationException("Invalid config");

ApplicationConfiguration.Initialize();

using var cts = new CancellationTokenSource();

var status = new StatusForm(cts);
status.Show();

var runner = new ShowRunner(config, status, cts.Token);

_ = Task.Run(() => runner.RunAsync());

Application.Run(status);

namespace WindowPlaylist
{
    
    public sealed class ShowRunner
    {
        private readonly ShowConfig _config;

        public ShowRunner(ShowConfig config, CancellationTokenSource cts, CancellationToken token)
        {
            _config = config;
        }

        public void Run()
        {
            while (true)
            {
                foreach (var desktop in _config.Desktops)
                {
                    Console.WriteLine($"Running {desktop.Name} [{desktop.Type}]");

                    try
                    {
                        RunDesktop(desktop);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error in {desktop.Name}: {ex}");
                        Thread.Sleep(TimeSpan.FromSeconds(10));
                    }
                }
            }
        }

        private void RunDesktop(DesktopConfig desktop)
        {
            switch (desktop.Type.ToLowerInvariant())
            {
                case "website":
                    WebsiteDriver.Show(desktop);
                    WaitDuration(desktop);
                    break;

                case "excel":
                    ExcelDriver.Show(desktop);
                    WaitDuration(desktop);
                    break;

                case "powerpoint":
                    PowerPointDriver.Show(desktop);
                    if (desktop.IsAutoDuration)
                        PowerPointDriver.WaitForSlideShowEnd();
                    else
                        WaitDuration(desktop);
                    break;

                default:
                    throw new InvalidOperationException($"Unknown desktop type: {desktop.Type}");
            }
        }

        private void WaitDuration(DesktopConfig desktop)
        {
            var seconds = desktop.DurationSeconds ?? _config.DefaultDurationSeconds;
            Thread.Sleep(TimeSpan.FromSeconds(seconds));
        }
    }
}