using Conduit.Engine.Mathematics;

namespace Conduit.Engine.Physics
{
    public struct Contact
    {
        public Rigidbody BodyA { get; set; }
        public Rigidbody BodyB { get; set; }
        public Vector2 Normal { get; set; }
        public float Depth { get; set; }
    }
}
