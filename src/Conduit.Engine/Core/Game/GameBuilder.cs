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

            GameRuntime runtime = GameRuntimeFactory.CreateDefault(_settings, _context);
            Game game = new(_settings, runtime);
            return game;
        }
    }
}
