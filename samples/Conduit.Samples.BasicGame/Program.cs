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
using Conduit.Engine.Mathematics;
using Conduit.Engine.Physics;

namespace Conduit.Samples.BasicGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Game game = new GameBuilder()
                .Configure(settings =>
                {
                    settings.Title = "Sample game";
                    settings.Resolution = new(1000, 600);

                    settings.MinimumLoggingLevel = LogLevel.Debug;
                    settings.UseVSync = false;
                    settings.LogOutput = LogOutput.Console;
                    settings.WindowMode = WindowMode.Windowed;
                    settings.MSAASamples = 4;
                    settings.TargetAspectRatio = AspectRatio.Free;
                })
                .AddScene<MainScene>("Main")
                .SetActiveScene("Main")
                .Build();

            game.Start();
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
            // somehow enforce some shader contract that graphics device use to set model/view/proj matrices, cuz rn it just looks at predefined strings and hope its there

            // add more xml documentation to classes

            var material = ctx.Resources.Defaults.Materials.Unlit;
            material.Color = new Color(1f, 1f, 1f, 1f);
            material.Texture = ctx.Resources.Load<ITexture>("test.jpg");
            material.Texture.GenerateMipmaps();

            var mat2 = material.Clone();
            mat2.Color = Color.FromHex("#a971de");

            Camera camera = new();
            Entity mainCam = new Entity("MainCamera")
                .Attach(camera);

            Vector2 pos = new(0f, 0f);
            Vector2 scale = new(2f, 2f);
            Transform transform = new Transform(pos, scale, 0f);

            Entity player = new Entity("Player")
                .Attach(transform)
                .Attach(new Rigidbody() )
                .Attach(new BoxCollider(new Vector2(1,1)))
                .Attach(new Renderer(Mesh.Circle, material))
                .Attach(new PlayerController() { Speed = 3f, Camera = camera, Transform = transform });

            Transform groundTransform = new();
            groundTransform.Position = new(0, -5);
            groundTransform.Scale = new(camera.OrthographicSize * 2f * ctx.Window.Size.X, 1);
            ctx.Logger.LogInformation($"");

            Entity ground = new Entity("Ground")
                .Attach(groundTransform)
                .Attach(new Renderer(Mesh.Quad))
                .Attach(new BoxCollider(new Vector2(1,1)))
                .Attach(new Rigidbody() { BodyType = RigidbodyType.Static});

            Vector2 size = new Vector2(
                camera.OrthographicSize * 2f * ctx.Window.Size.X / ctx.Window.Size.Y,
                camera.OrthographicSize * 2f);

            //Transform backgroundTransform = new Transform(Vector2.Zero, size, 0f);

            //ctx.Window.OnResize += (x) =>
            //{
            //    backgroundTransform.Scale = new Vector2(
            //        camera.OrthographicSize * 2f * x.X / x.Y,
            //        camera.OrthographicSize * 2f);
            //};

            //Entity background = new Entity("Background")
            //    .Attach(backgroundTransform)
            //    .Attach(new Renderer(Mesh.Quad, mat2));

            //AddEntity(background);
            AddEntity(ground);
            AddEntity(player);
            AddEntity(mainCam);
        }
    }

    public class PlayerController : Behaviour
    {
        public required float Speed { get; init; }
        public required Transform Transform { get; init; }
        public required Camera Camera { get; init; }
        private float _worldWidth;
        private float _worldHeight;

        [OnStart]
        public void Start()
        {

        }

        [OnUpdate]
        public void Update(float dt)
        {
            _worldHeight = Camera.OrthographicSize * 2f;
            _worldWidth = _worldHeight * Context.Window.AspectRatio;

            if (Context.Input.GetKey(Key.W))
                Transform.Position.Y += Speed * dt;
            if (Context.Input.GetKey(Key.S))
                Transform.Position.Y -= Speed * dt;
            if (Context.Input.GetKey(Key.D))
                Transform.Position.X += Speed * dt;
            if (Context.Input.GetKey(Key.A))
                Transform.Position.X -= Speed * dt;

            //if (Math.Abs(Transform.Position.X) >= (_worldWidth / 2) / Transform.Scale.X || 
            //    Math.Abs(Transform.Position.Y) >= (_worldHeight / 2) / Transform.Scale.Y)
            //    Context.Scenes.ChangeScene("Main", SceneTransitionType.Reset);

            Context.Logger.LogDebug($"FPS: {Context.Window.FPS:F2}");
        }
    }
}
