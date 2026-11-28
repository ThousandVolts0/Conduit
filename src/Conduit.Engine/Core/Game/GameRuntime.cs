using Conduit.Engine.Content;
using Conduit.Engine.Graphics;
using Conduit.Engine.Physics;
using Conduit.Engine.Rendering;
using Microsoft.Extensions.Logging;
using Silk.NET.Input;
using Silk.NET.Windowing;
using System;
using System.Collections.Generic;
using System.Text;

namespace Conduit.Engine.Core.Game
{
    internal class GameRuntime : IDisposable
    {
        internal RenderPipeline RenderPipeline { get; }
        internal IGraphicsDevice GraphicsDevice { get; }
        internal ILoggerFactory LoggerFactory { get; }
        internal IResourceProvider Resources { get; }
        internal SceneManager SceneManager { get; }
        internal BehaviourDispatcher BehaviourDispatcher { get; }
        internal BehaviourRegistry BehaviourRegistry { get; }
        internal PhysicsEngine Physics { get; }
        internal IInputContext? Input { get; private set; } = null;

        internal GameRuntime(
            SceneManager scenes,
            IResourceProvider resources,
            RenderPipeline renderPipeline,
            IGraphicsDevice graphicsDevice,
            ILoggerFactory loggerFactory,
            BehaviourRegistry behaviourRegistry,
            BehaviourDispatcher behaviourDispatcher,
            PhysicsEngine physics)
        {
            SceneManager = scenes;
            Resources = resources;
            RenderPipeline = renderPipeline;
            GraphicsDevice = graphicsDevice;
            LoggerFactory = loggerFactory;
            BehaviourRegistry = behaviourRegistry;
            BehaviourDispatcher = behaviourDispatcher;
            Physics = physics;
        }

        public void Initialize(IWindow window)
        {
            Input = window.CreateInput();

            GraphicsDevice.Initialize(window);
            GraphicsDevice.SetClearColor(System.Drawing.Color.CornflowerBlue);

            Resources.InitializeDefaults();
        }

        public void Dispose()
        {
            Resources.Dispose();
            GraphicsDevice.Dispose();

            SceneManager.Dispose();
            Input?.Dispose();

            LoggerFactory.Dispose();
        }
    }
}
