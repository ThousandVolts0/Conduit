using Conduit.Engine.Mathematics;
using Microsoft.Extensions.Logging;

namespace Conduit.Engine.Core.Game
{
    public class GameSettings
    {
        public string Title { get; set; } = "New Game";
        public Vector2Int Resolution { get; set; }
        public WindowMode WindowMode { get; set; } = WindowMode.Windowed;
        public AspectRatio TargetAspectRatio { get; set; } = AspectRatio.Free;
        public bool UseVSync { get; set; } = true;
        public float TargetFrameRate { get; set; } = 0;
        public float TickRate { get; set; } = 60f;
        public int? MSAASamples = null;

        public LogLevel MinimumLoggingLevel { get; set; } = LogLevel.Information;
        public LogOutput LogOutput { get; set; } = LogOutput.None;
    }

    public readonly record struct AspectRatio(int Width, int Height)
    {
        public static AspectRatio Free { get; } = new(0, 0);
        public static AspectRatio Classic { get; } = new(4, 3);
        public static AspectRatio Widescreen { get; } = new(16, 9);
        public static AspectRatio WidescreenTall { get; } = new(16, 10);
        public static AspectRatio Ultrawide { get; } = new(21, 9);
        public static AspectRatio Square { get; } = new(1, 1);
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
