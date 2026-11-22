using Microsoft.Extensions.Logging;

namespace Conduit.Engine.Core
{
    public class SceneManager : IDisposable
    {
        public event Action<Scene>? OnSceneActivated;
        public event Action<Scene>? OnSceneDeactivated;
        public Scene? ActiveScene { get; private set; }

        private readonly Dictionary<string, Scene> _registeredScenes = new();

        private readonly ILogger<SceneManager> _logger;
        public SceneManager(ILogger<SceneManager> logger)
        {
            _logger = logger;
        }

        public void RegisterScene(Scene scene, string name)
        {
            if (_registeredScenes.ContainsKey(name))
                throw new InvalidOperationException($"Scene '{name}' is already registered.");

            _registeredScenes.Add(name, scene);
            _logger.LogDebug($"Scene '{name}' registered.");
        }

        public void UnregisterScene(string name)
        {
            if (!_registeredScenes.ContainsKey(name))
                throw new InvalidOperationException($"Scene '{name}' is not registered.");

            if (ActiveScene == _registeredScenes[name])
                throw new InvalidOperationException($"Cannot unregister the active '{name}' scene, set another scene active first");

            _registeredScenes.Remove(name);
            _logger.LogDebug($"Scene '{name}' unregistered.");
        }

        public void SetActiveScene(string name, SceneTransitionType transitionType = SceneTransitionType.Reset)
        {
            if (!_registeredScenes.TryGetValue(name, out Scene? scene))
                throw new InvalidOperationException($"Scene '{name}' is not registered.");

            if (transitionType == SceneTransitionType.Reset)
                ActiveScene?.Reset();

            if (ActiveScene != null)
                OnSceneDeactivated?.Invoke(ActiveScene);

            ActiveScene = scene;

            OnSceneActivated?.Invoke(ActiveScene);
        }

        public void Dispose()
        {
            foreach (var scene in _registeredScenes.Values)
            {
                if (scene is IDisposable disposableScene)
                    disposableScene.Dispose();
            }

            _registeredScenes.Clear();
            ActiveScene = null;
            OnSceneActivated = null; // Unsubscribe event handlers
            OnSceneDeactivated = null; // Unsubscribe event handlers
        }
    }

    public enum SceneTransitionType
    {
        Reset,
        KeepContents
    }
}
