using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowPlaylist.Drivers
{
    public static class PowerPointDriver
    {
        private static dynamic? _powerPoint;
        private static dynamic? _presentation;

        public static void Show(DesktopConfig config)
        {
            _powerPoint ??= Activator.CreateInstance(Type.GetTypeFromProgID("PowerPoint.Application")!);
            _powerPoint.Visible = true;

            ClosePresentation();

            _presentation = _powerPoint.Presentations.Open(
                config.ResourceUri,
                WithWindow: true
            );

            _presentation.SlideShowSettings.Run();
        }

        public static void WaitForSlideShowEnd()
        {
            while (true)
            {
                try
                {
                    var count = _powerPoint.SlideShowWindows.Count;
                    if (count == 0)
                        return;
                }
                catch
                {
                    return;
                }

                Thread.Sleep(500);
            }
        }

        private static void ClosePresentation()
        {
            if (_presentation == null)
                return;

            try
            {
                _presentation.Close();
            }
            catch
            {
            }

            _presentation = null;
        }
    }
}
