using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

namespace WindowPlaylist.Drivers
{

    public static class WebsiteDriver
    {
        private static Process? _edge;

        public static void Show(DesktopConfig config)
        {
            _edge?.Kill(true);

            _edge = Process.Start(new ProcessStartInfo
            {
                FileName = "msedge.exe",
                Arguments = $"--app=\"{config.ResourceUri}\" --start-fullscreen",
                UseShellExecute = true
            });
        }
    }
}
