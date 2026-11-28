using Conduit.Engine.Components;
using Conduit.Engine.Core.Game.Abstractions;
using Conduit.Engine.Mathematics;
using Conduit.Engine.Physics;
using Microsoft.Extensions.Logging;
using Silk.NET.Windowing;

namespace Conduit.Engine.Core.Game
{
    public sealed class Game : IDisposable
    {
        public GameSettings Settings { get; }
        public GameState State { get; private set; } = GameState.Created;

        private readonly GameRuntime _runtime;
        private readonly IWindow _window;
        private readonly ILogger<Game> _logger;

        private GameContext? _context = null;
        private float _tickElapsed = 0f;
        private float _fpsElapsed = 0f;
        private int _frameCount = 0;

        internal Game(IWindow window, GameSettings settings, GameRuntime runtime)
        {
            Settings = settings;
            _runtime = runtime;
            _window = window;
            _logger = _runtime.LoggerFactory.CreateLogger<Game>();
        }

        public void Start()
        {
            if (State != GameState.Created) 
                throw new InvalidOperationException("Game must be in 'Created' state when running");

            _window.Load += OnLoad;
            _window.Closing += () => OnClose(false);
            _window.Update += (dt) => OnUpdate((float)dt);
            _window.Render += (dt) => OnRender((float)dt);
            _window.Resize += (newSize) => OnResize((Vector2Int)newSize);

            try
            {
                _window.Run();
            }
            finally
            {
                _window.Dispose();
            }
        }

        public void Stop() => OnClose(true);

        private void OnLoad()
        {
            State = GameState.Loading;

            _runtime.Initialize(_window);

            GameInput inputApi = new GameInput(_runtime.Input!, _runtime.LoggerFactory.CreateLogger<GameInput>());
            GameWindow windowApi = new GameWindow(_window, _runtime.LoggerFactory.CreateLogger<GameWindow>());

            _context = new GameContext(
                _logger,
                _runtime.SceneManager,
                _runtime.Resources,
                inputApi,
                windowApi);

            _runtime.SceneManager.OnSceneActivated += LoadScene;
            _runtime.SceneManager.OnSceneDeactivated += UnloadScene;

            State = GameState.Running;
        }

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

            CalculateFPS(deltaTime);

            _runtime.SceneManager.ProcessQueuedTransitions();
            _context!.Input.UpdatePreviousState();
        }

        private void OnTick(float fixedDeltaTime)
        {
            _runtime.Physics.Tick(fixedDeltaTime);
            _runtime.BehaviourDispatcher.Tick(fixedDeltaTime);
        }

        private void OnRender(float dt)
        {
            _runtime.GraphicsDevice.Clear();

            Scene? activeScene = _runtime.SceneManager.ActiveScene;
            if (activeScene != null)
                _runtime.RenderPipeline.Render(activeScene);
        }

        private void OnClose(bool stopped)
        {
            if (State != GameState.Running) 
                throw new InvalidOperationException("Game must be in 'Running' state when closing/stopping");

            if (stopped)
                _window.Close();

            State = GameState.Stopped;
            Dispose();
        }

        private void OnResize(Vector2Int newSize) { }

        private void CalculateFPS(float dt)
        {
            _frameCount++;
            _fpsElapsed += dt;

            if (_fpsElapsed >= 1.0)
            {
                _context!.Window.UpdateFPS(_frameCount / _fpsElapsed);
                _frameCount = 0;
                _fpsElapsed = 0;
            }
        }

        private void LoadScene(Scene scene)
        {
            scene.Initialize(_context!); // Silently fails if already initialized
            scene.Activate(_context!);

            _runtime.BehaviourRegistry.CollectBehaviours(scene.GetComponentsOfDerivedTypeInEntities<Behaviour>());
            _runtime.Physics.CollectRigidbodies(scene.GetComponentsOfTypeInEntities<Rigidbody>());

            _runtime.BehaviourDispatcher.Start();
        }

        private void UnloadScene(Scene scene)
        {
            scene.Deactivate(_context!);
        }

        public void Dispose()
        {
            ObjectDisposedException.ThrowIf(State == GameState.Disposed, this);

            _context?.Input.Dispose();
            _context?.Window.Dispose();

            _runtime.Dispose();

            State = GameState.Disposed;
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
