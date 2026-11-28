using System.Drawing;
using System.Numerics;
using Conduit.Engine.Mathematics;
using Conduit.Engine.Rendering.Viewports;

namespace Conduit.Engine.Components
{
    public sealed class Camera : Component
    {
        public float OrthographicSize { get; set; } = 5.0f;
        public float NearPlane { get; set; } = 0.1f;
        public float FarPlane { get; set; } = 100.0f;

        public NormalizedViewport ViewRectangle { get; set; } = NormalizedViewport.Fullscreen;

        internal Matrix4x4 GetProjectionMatrix(Vector2Int windowSize)
        {
            Viewport view = ViewRectangle * windowSize;
            float aspectRatio = (float)view.Width / view.Height;
            float left = -aspectRatio * OrthographicSize;
            float right = aspectRatio * OrthographicSize;
            float bottom = -OrthographicSize;
            float top = OrthographicSize;

            return Matrix4x4.CreateOrthographicOffCenter(left, right, bottom, top, NearPlane, FarPlane);
        }

        internal Matrix4x4 GetViewMatrix(Transform? transform = null)
        {
            if (transform == null)
                return Matrix4x4.Identity;

            if (!Matrix4x4.Invert(transform.GetModelMatrix(), out Matrix4x4 res))
                throw new InvalidOperationException("Transform is not invertible");

            return res;
        }
    }
}
