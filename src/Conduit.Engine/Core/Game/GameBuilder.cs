using Silk.NET.Maths;
using Silk.NET.Windowing;
using Microsoft.Extensions.Logging;
using Conduit.Engine.Graphics.Shaders;
using Conduit.Engine.Graphics;
using Conduit.Engine.Content.Loaders;
using Conduit.Engine.Content;
using Conduit.Engine.Rendering;
using Conduit.Engine.Graphics.Materials;
using Conduit.Engine.Graphics.Textures;
using Conduit.Engine.Extensions.Logging;

namespace Conduit.Engine.Core.Game
{
    public class GameBuilder
    {
        private readonly GameSettings _settings = new();
        private readonly GameBuilderContext _context = new();

        public GameBuilder AddScene<T>(string name) where T : Scene, new()
        {
            ArgumentNullException.ThrowIfNullOrWhiteSpace(name);

            if (_context.Scenes.ContainsKey(name))
                throw new ArgumentException($"Scene '{name}' is already registered.");

            _context.Scenes[name] = new T();
            return this;
        }

        public GameBuilder AddScene(Scene scene, string name)
        {
            ArgumentNullException.ThrowIfNullOrWhiteSpace(name);

            if (_context.Scenes.ContainsKey(name))
                throw new ArgumentException($"Scene '{name}' is already registered.");

            _context.Scenes[name] = scene;
            return this;
        }

        public GameBuilder SetActiveScene(string name)
        {
            ArgumentNullException.ThrowIfNullOrWhiteSpace(name);

            if (!_context.Scenes.TryGetValue(name, out Scene? scene))
                throw new ArgumentException($"Scene '{name}' is not registered.");

            _context.StartSceneId = name;
            return this;
        }

        public GameBuilder Configure(Action<GameSettings> configure)
        {
            configure(_settings);
            return this;
        }

        public Game Build()
        {
            ArgumentNullException.ThrowIfNullOrWhiteSpace(_context.StartSceneId);
            ArgumentOutOfRangeException.ThrowIfZero(_context.Scenes.Count);

            IWindow window = CreateWindow();
            GameRuntime runtime = GameRuntimeFactory.CreateDefault(window, _settings, _context);
            Game game = new(window, _settings, runtime);
            return game;
        }
        
        private IWindow CreateWindow()
        {
            IWindow window = Window.Create(CreateWindowOptions(_settings));
            IMonitor? monitor = window.Monitor ?? Silk.NET.Windowing.Monitor.GetMainMonitor(window);

            if (_settings.WindowMode == WindowMode.BorderlessFullscreen)
                window.Size = new Vector2D<int>(monitor.Bounds.Size.X, monitor.Bounds.Size.Y - 1);  // subtract 1 px vertically to break independent flip promotion for borderless

            window.Center(monitor);
            return window;
        }

        private static WindowOptions CreateWindowOptions(GameSettings settings)
        {
            return WindowOptions.Default with
            {
                Title = settings.Title,
                VSync = settings.UseVSync,
                FramesPerSecond = settings.UseVSync ? 0 : settings.TargetFrameRate,

                Size = (Vector2D<int>)settings.Resolution,
                WindowBorder = settings.WindowMode switch
                {
                    WindowMode.Windowed => WindowBorder.Resizable,
                    WindowMode.BorderlessFullscreen => WindowBorder.Hidden,
                    WindowMode.BorderlessWindowed => WindowBorder.Hidden,
                    _ => default
                },
                WindowState = settings.WindowMode switch
                {
                    WindowMode.ExclusiveFullscreen => WindowState.Fullscreen,
                    _ => default
                },
                Samples = settings.MSAASamples
            };
        }
    }
}
