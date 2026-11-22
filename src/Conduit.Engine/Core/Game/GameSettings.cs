using Conduit.Engine.Mathematics;
using Microsoft.Extensions.Logging;

namespace Conduit.Engine.Core.Game
{
    public class GameSettings
    {
        public Vector2Int Resolution { get; set; }
        public string Title { get; set; } = "New Game";
        public bool UseVSync { get; set; } = true;
        public WindowMode WindowMode { get; set; } = WindowMode.Windowed;
        public float TargetFrameRate { get; set; } = 0;
        public float TickRate { get; set; } = 60f;
        public int? MSAASamples = null;

        public LogLevel MinimumLoggingLevel { get; set; } = LogLevel.Information;
        public LogOutput LogOutput { get; set; } = LogOutput.None;
    }

    [Flags]
    public enum LogOutput
    {
        None = 0,
        Console = 1 << 0,
        Debug = 1 << 1,
        File = 1 << 3
    }

    public enum WindowMode
    {
        BorderlessFullscreen,
        ExclusiveFullscreen,
        BorderlessWindowed,
        Windowed
    }
}
