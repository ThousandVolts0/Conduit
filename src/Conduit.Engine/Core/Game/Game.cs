using Conduit.Engine.Attributes;
using Conduit.Engine.Content;
using Conduit.Engine.Core.Game.Abstractions;
using Conduit.Engine.Graphics;
using Conduit.Engine.Rendering;
using Microsoft.Extensions.Logging;
using Silk.NET.GLFW;
using Silk.NET.Input;
using Silk.NET.Maths;
using Silk.NET.Windowing;
using System.Drawing;
using System.Reflection;

namespace Conduit.Engine.Core.Game
{
    public sealed class Game : IDisposable
    {
        public GameSettings Settings { get; }
        public GameState State { get; private set; } = GameState.Created;

        private readonly GameRuntime _runtime;
        private readonly ILogger<Game> _logger;
        private GameContext? _context = null;

        internal Game(GameSettings settings, GameRuntime runtime)
        {
            Settings = settings;
            _runtime = runtime;
            _logger = _runtime.LoggerFactory.CreateLogger<Game>();
        }

        public void Run()
        {
            if (State != GameState.Created) 
                throw new InvalidOperationException("Game has already been started");

            _runtime.Window.Load += OnInitialize;
            _runtime.Window.Update += (dt) => OnUpdate((float)dt);
            _runtime.Window.Render += (dt) => OnRender((float)dt);
            _runtime.Window.Closing += OnClosing;
            _runtime.Window.Resize += OnResize;

            _runtime.Window.Run();
            _runtime.Window.Dispose();
        }

        private void OnInitialize()
        {
            State = GameState.Loading;

            ArgumentNullException.ThrowIfNull(_runtime.SceneManager.ActiveScene);

            _runtime.Initialize();

            GameInput inputApi = new GameInput(_runtime.Input!, _runtime.LoggerFactory.CreateLogger<GameInput>());
            GameWindow windowApi = new GameWindow(_runtime.Window, _runtime.LoggerFactory.CreateLogger<GameWindow>());

            _context = new GameContext(
                _logger,
                _runtime.SceneManager,
                _runtime.Resources,
                inputApi,
                windowApi);

            _runtime.SceneManager.OnSceneActivated += LoadScene;
            _runtime.SceneManager.OnSceneDeactivated += UnloadScene;

            LoadScene(_runtime.SceneManager.ActiveScene);

            State = GameState.Running;
        }

        private void LoadScene(Scene scene)
        {
            scene.Initialize(_context!); // Silently fails if already initialized
            scene.Activate(_context!);

            _runtime.BehaviourRegistry.SetScene(scene);
            _runtime.BehaviourDispatcher.Start();
        }

        private void UnloadScene(Scene scene)
        {
            scene.Deactivate(_context!);
        }

        private float _tickElapsed = 0f;
        private float _fpsElapsed = 0f;
        private int _frameCount = 0;
        private void OnUpdate(float deltaTime)
        {
            _runtime.BehaviourDispatcher.Update(deltaTime);

            _tickElapsed += MathF.Min(deltaTime, 0.25f);
            float fixedStep = 1f / Settings.TickRate;

            while (_tickElapsed >= fixedStep)
            {
                OnTick(fixedStep);
                _tickElapsed -= fixedStep;
            }

            _frameCount++;
            _fpsElapsed += deltaTime;

            if (_fpsElapsed >= 1.0)
            {
                _context!.Window.UpdateFPS(_frameCount / _fpsElapsed);
                _frameCount = 0;
                _fpsElapsed = 0;
            }

            _context!.Input.UpdatePreviousState();
        }

        private void OnTick(float fixedDeltaTime)
        {
            _runtime.BehaviourDispatcher.Tick(fixedDeltaTime);
        }

        private void OnRender(float dt)
        {
            _runtime.GraphicsDevice.Clear();

            Scene? activeScene = _runtime.SceneManager.ActiveScene;
            if (activeScene != null)
                _runtime.RenderPipeline.Render(activeScene);
        }

        private void OnClosing()
        {
            Dispose();
        }

        private void OnResize(Vector2D<int> newSize)
        {

        }

        public void Dispose()
        {
            if (State == GameState.Disposed) 
                throw new InvalidOperationException("Game already disposed");

            State = GameState.Disposed;

            _context?.Input.Dispose();
            _context?.Window.Dispose();

            _runtime.Dispose();
        }
    }

    public enum GameState
    {
        Created,
        Loading,
        Running,
        Stopped,
        Disposed
    }
}
