using Conduit.Engine.Mathematics;
using System.Drawing;
namespace Conduit.Engine.Rendering.Viewports
{
    // Represents a rectangular part of the screen using normalized coordinates (0.0 to 1.0) for X and Y, and width and height as fractions of the total screen size.
    public struct NormalizedViewport
    {
        public float X { get; }
        public float Y { get; }

        public float Width { get; }
        public float Height { get; }

        public NormalizedViewport(float x, float y, float width, float height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        public static NormalizedViewport Fullscreen => new NormalizedViewport(0f, 0f, 1f, 1f);
        public static Viewport operator *(NormalizedViewport view, Vector2Int size)
        {
            return new Viewport(
                view.X * size.X,
                view.Y * size.Y,
                view.Width * size.X,
                view.Height * size.Y
            );
        }

        public static Viewport operator * (NormalizedViewport normalizedView, Viewport view)
        {
            return new Viewport(
                view.X + (view.Width * normalizedView.X),
                view.Y + (view.Height * normalizedView.Y),
                view.Width * normalizedView.Width,
                view.Height * normalizedView.Height
            );
        }
    }
}
