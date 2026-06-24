using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace WindowPlaylist
{

    public sealed class ShowConfig
    {
        public string PcName { get; set; } = "";
        public int DefaultDurationSeconds { get; set; } = 60;
        public List<DesktopConfig> Desktops { get; set; } = [];
    }

    public sealed class DesktopConfig
    {
        public string Name { get; set; } = "";
        public string Type { get; set; } = "";
        public string ResourceUri { get; set; } = "";

        public int? DurationSeconds { get; set; }

        // Allows "auto" for PowerPoint
        public string? Duration { get; set; }

        public string? Sheet { get; set; }
        public string? FocusName { get; set; }

        public bool IsAutoDuration =>
            string.Equals(Duration, "auto", StringComparison.OrdinalIgnoreCase);
    }
}
