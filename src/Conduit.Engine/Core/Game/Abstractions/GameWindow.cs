using Conduit.Engine.Mathematics;
using Microsoft.Extensions.Logging;
using Silk.NET.Maths;
using Silk.NET.Windowing;
using System.Drawing;

namespace Conduit.Engine.Core.Game.Abstractions
{
    public class GameWindow : IDisposable
    {
        public Vector2Int Size => (Vector2Int)_window.Size;
        public Vector2Int Position => (Vector2Int)_window.Position;
        public float AspectRatio => (float)Size.X / Size.Y;

        public event Action<Vector2Int>? OnResize;
        public event Action<Vector2Int>? OnMove;

        public WindowState WindowState => _window.WindowState;
        public double FPS => _fps;

        public void SetPosition(Vector2Int newPos) => _window.Position = (Vector2D<int>)newPos;
        public void SetSize(Vector2Int newSize) => _window.Size = (Vector2D<int>)newSize;
        public void SetWindowState(WindowState newState) => _window.WindowState = newState;

        private float _fps = 0f;
        private readonly IWindow _window;
        private readonly ILogger<GameWindow> _logger;
        public GameWindow(IWindow window, ILogger<GameWindow> logger)
        {
            _window = window;
            _logger = logger;

            _window.Move += HandleMove;
            _window.Resize += HandleResize;
        }

        internal void UpdateFPS(float fps) => _fps = fps;

        private void HandleMove(Vector2D<int> pos) => OnMove?.Invoke((Vector2Int)pos);
        private void HandleResize(Vector2D<int> size) => OnResize?.Invoke((Vector2Int)size);

        public void Dispose()
        {
            _window.Move -= HandleMove;
            _window.Resize -= HandleResize;
        }
    }
}
