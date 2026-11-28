using Conduit.Engine.Mathematics;

namespace Conduit.Engine.Physics
{
    // AABB 
    public struct Bounds
    {
        public Vector2 Min { get; set; }
        public Vector2 Max { get; set; }

        public Bounds(Vector2 min, Vector2 max)
        {
            Min = min;
            Max = max;
        }

        public Vector2 Center => (Min + Max) * 0.5f;
        public Vector2 HalfExtents => (Min - Max) * 0.5f;
    }
}
