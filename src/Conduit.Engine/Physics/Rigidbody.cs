using Conduit.Engine.Components;
using Conduit.Engine.Mathematics;
using System;
using System.Collections.Generic;
using System.Text;

namespace Conduit.Engine.Physics
{
    public sealed class Rigidbody : Component
    {
        private Vector2 _velocity;
        public ref Vector2 Velocity => ref _velocity;

        public float Mass { get; set; } = 1.0f;
        public float Bounciness { get; set; } = 1.0f;

        public RigidbodyType BodyType { get; set; } = RigidbodyType.Dynamic;
        public float GravityScale { get; set; } = 1.0f;

        public bool FreezeRotation { get; set; } = false;
        public float InverseMass => BodyType == RigidbodyType.Static ? 0 : 1 / Mass;
    }

    public enum RigidbodyType
    {
        Dynamic,
        Kinematic,
        Static
    }
}
