using Conduit.Engine.Attributes;
using Conduit.Engine.Components;
using Conduit.Engine.Core;
using Conduit.Engine.Core.Game;
using Conduit.Engine.Core.Game.Abstractions;
using Conduit.Engine.Graphics.Textures;
using Microsoft.Extensions.Logging;
using System.Numerics;
using Vector2 = Conduit.Engine.Mathematics.Vector2;
using Silk.NET.Input;
using Conduit.Engine.Content;
using System.Net.Mime;
using Conduit.Engine.Mathematics;

namespace Conduit.Samples.BasicGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Game game = new GameBuilder()
                .Configure((settings) =>
                {
                    settings.Title = "Sample game";
                    settings.Resolution = new(1000, 600);

                    settings.MinimumLoggingLevel = LogLevel.Debug;
                    settings.UseVSync = true;
                    settings.LogOutput = LogOutput.Console;
                    settings.WindowMode = WindowMode.Windowed;
                    settings.MSAASamples = 4;
                })
                .AddScene<MainScene>("Main")
                .SetActiveScene("Main")
                .Build();

            game.Run();
        }
    }

    public class MainScene : Scene
    {
        protected override void OnInitialize(GameContext ctx)
        {
            ctx.Logger.LogCritical("Initializing Main");

            // todo:
            // add source generator that generates csharp material class from .mat files using their .shader reference
            // add more tests, and improve the ones that exists, use Theory more
            // also return that generated class from resource loader, as it self, not the broad Material instance, so u can access its individual properties
            // make unlit material accept plain color and not require texture, maybe just pass in flat white texture as default

            // add gl sampler objects to allow easier and more modular configuration of sampler settings for textures
            // simplify shapes that inherit from IRenderable (Quad, Circle, etc) to make it more centralized maybe Shape.Quad or smth
            // somehow enforce some shader contract that graphics device use to set model/view/proj matrices, cuz rn it just looks at predefined strings and hope its there

            // add more xml documentation to classes

            var material = ctx.Resources.Defaults.Materials.Unlit;
            material.Color = new Vector4(1f, 1f, 1f, 1f);
            material.Texture = ctx.Resources.Load<ITexture>("test.jpg");
            material.Texture.GenerateMipmaps();

            Camera camera = new();
            Entity mainCam = new Entity("MainCamera")
                .Attach(camera);

            Vector2 pos = new(0f, 0f);
            Vector2 scale = new(2f, 2f);
            Transform transform = new Transform(pos, scale, 0f);

            Entity player = new Entity("Player")
                .Attach(transform)
                .Attach(new Renderer(Mesh.Circle, material))
                .Attach(new PlayerController() { Speed = 3f, Camera = camera, Transform = transform });
            
            AddEntity(player);
            AddEntity(mainCam);
        }
    }

    public class PlayerController : Behaviour
    {
        public float Speed { get; init; } = 1f;
        public required Transform Transform { get; init; }
        public required Camera Camera { get; init; }
        private float _worldWidth;
        private float _worldHeight;

        [OnStart]
        public void Start()
        {
            _worldHeight = Camera.OrthographicSize * 2f;
            _worldWidth = _worldHeight * Context.Window.AspectRatio;
        }

        [OnUpdate]
        public void Update(float dt)
        {
            if (Context.Input.GetKey(Key.W))
                Transform.Position.Y += Speed * dt;
            if (Context.Input.GetKey(Key.S))
                Transform.Position.Y -= Speed * dt;
            if (Context.Input.GetKey(Key.D))
                Transform.Position.X += Speed * dt;
            if (Context.Input.GetKey(Key.A))
                Transform.Position.X -= Speed * dt;

            if (Math.Abs(Transform.Position.X) >= (_worldWidth / 2) / Transform.Scale.X || 
                Math.Abs(Transform.Position.Y) >= (_worldHeight / 2) / Transform.Scale.Y)
                Context.Scenes.SetActiveScene("Main", SceneTransitionType.Reset);

            Context.Logger.LogInformation($"FPS: {Context.Window.FPS:F2}");
        }
    }
}
