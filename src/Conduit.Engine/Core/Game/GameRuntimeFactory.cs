using Conduit.Engine.Content;
using Conduit.Engine.Content.Loaders;
using Conduit.Engine.Extensions.Logging;
using Conduit.Engine.Graphics;
using Conduit.Engine.Graphics.Materials;
using Conduit.Engine.Graphics.Shaders;
using Conduit.Engine.Graphics.Textures;
using Conduit.Engine.Rendering;
using Microsoft.Extensions.Logging;
using Silk.NET.Maths;
using Silk.NET.Windowing;
using System;
using System.Collections.Generic;
using System.Runtime;
using System.Text;

namespace Conduit.Engine.Core.Game
{
    internal class GameRuntimeFactory
    {
        internal static GameRuntime CreateDefault(GameSettings settings, GameBuilderContext context)
        {
            IWindow window = Window.Create(CreateWindowOptions(settings));
            IMonitor? monitor = window.Monitor ?? Silk.NET.Windowing.Monitor.GetMainMonitor(window);

            if (settings.WindowMode == WindowMode.BorderlessFullscreen)
                window.Size = new Vector2D<int>(monitor.Bounds.Size.X, monitor.Bounds.Size.Y - 1);  // subtract 1 px vertically to break independent flip promotion for borderless

            window.Center(monitor);

            ILoggerFactory loggerFactory = LoggerFactory.Create(CreateLoggingConfig(settings));

            ILogger<OpenGLGraphicsDevice> graphicsLogger = loggerFactory.CreateLogger<OpenGLGraphicsDevice>();
            ILogger<RenderPipeline> renderPipelineLogger = loggerFactory.CreateLogger<RenderPipeline>();
            ILogger<SceneManager> sceneLogger = loggerFactory.CreateLogger<SceneManager>();
            ILogger<BehaviourDispatcher> behaviourLogger = loggerFactory.CreateLogger<BehaviourDispatcher>();

            IGraphicsDevice graphicsDevice = new OpenGLGraphicsDevice(graphicsLogger);

            Dictionary<Type, object> _resourceLoaders = new()
            {
                { typeof(ITexture), new TextureResourceLoader(loggerFactory.CreateLogger<TextureResourceLoader>(), graphicsDevice) },
                { typeof(Material), new MaterialResourceLoader(loggerFactory.CreateLogger<MaterialResourceLoader>()) },
                { typeof(IShader), new ShaderResourceLoader(loggerFactory.CreateLogger<ShaderResourceLoader>(), graphicsDevice) }
            };

            IResourceProvider resources = new Resources(_resourceLoaders);
            RenderPipeline renderPipeline = new(graphicsDevice, window, renderPipelineLogger, resources);
            SceneManager sceneManager = new(sceneLogger);

            BehaviourRegistry behaviourRegistry = new();
            BehaviourDispatcher behaviourDispatcher = new(behaviourRegistry, behaviourLogger);

            foreach (var kvp in context.Scenes)
                sceneManager.RegisterScene(kvp.Value, kvp.Key);

            sceneManager.SetActiveScene(context.StartSceneId);

            return new GameRuntime(
                window,
                sceneManager,
                resources,
                renderPipeline,
                graphicsDevice,
                loggerFactory,
                behaviourRegistry,
                behaviourDispatcher);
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

        private static Action<ILoggingBuilder> CreateLoggingConfig(GameSettings settings)
        {
            return (logger) =>
            {
                logger.SetMinimumLevel(settings.MinimumLoggingLevel);

                if (settings.LogOutput.HasFlag(LogOutput.Console))
                    logger.AddConsole();

                if (settings.LogOutput.HasFlag(LogOutput.File))
                    logger.AddFile();

                if (settings.LogOutput.HasFlag(LogOutput.Debug))
                    logger.AddDebug();
            };
        }
    }
}
