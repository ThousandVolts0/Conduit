using Conduit.Engine.Components;
using Microsoft.Extensions.Logging;
using Silk.NET.OpenGL;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Conduit.Engine.Physics
{
    public class ContactResolver
    {
        private const float PositionCorrectionFactor = 0.8f;
        private const float PenetrationSlop = 0.01f;
        private const float FrictionCoefficient = 0.3f;
        private readonly ILogger<ContactResolver> _logger;

        public ContactResolver(ILogger<ContactResolver> logger)
        {
            _logger = logger;
        }

        public void Resolve(Rigidbody a, Rigidbody b, Contact contact)
        {
            if (!a.Entity.HasComponent<Transform>() || !b.Entity.HasComponent<Transform>())
            {
                _logger.LogError($"Both rigidbodies involved in a collision must have transform component. Details: '{a.Entity.Name}' in contact with '{b.Entity.Name}'");
                return;
            }

            // Push bodies apart
            float totalInvMass = a.InverseMass + b.InverseMass;
            if (totalInvMass == 0) return; // Both are static

            Transform aTransform = a.Entity.GetComponent<Transform>()!;
            Transform bTransform = b.Entity.GetComponent<Transform>()!;

            float correction = Math.Max(contact.Depth - PenetrationSlop, 0f) 
                / totalInvMass * PositionCorrectionFactor;

            aTransform.Position.X -= contact.Normal.X * correction * a.InverseMass;
            aTransform.Position.Y -= contact.Normal.Y * correction * a.InverseMass;
            bTransform.Position.X += contact.Normal.X * correction * b.InverseMass;
            bTransform.Position.Y += contact.Normal.Y * correction * b.InverseMass;

            // Velocity along normal
            float relativeVelocity = 
                (b.Velocity.X - a.Velocity.X) * contact.Normal.X +
                (b.Velocity.Y - a.Velocity.Y) * contact.Normal.Y;

            if (relativeVelocity > 0) return; // Bodies already seperating

            // Restitution coefficient
            float restitution = Math.Min(a.Bounciness, b.Bounciness);

            // Impulse magnitude
            float impulse = -(1 + restitution) * relativeVelocity / totalInvMass;

            // Apply impulse
            a.Velocity.X -= impulse * contact.Normal.X * a.InverseMass;
            a.Velocity.Y -= impulse * contact.Normal.Y * a.InverseMass;
            b.Velocity.X += impulse * contact.Normal.X * b.InverseMass;
            b.Velocity.Y += impulse * contact.Normal.Y * b.InverseMass;

            ApplyFriction(a, b, contact, impulse);
        }

        private void ApplyFriction(Rigidbody a, Rigidbody b, Contact contact, float impulse)
        {
            // Friction acts parallel to the contact surface, so rotate 90 degrees to get tangent
            float tangentX = -contact.Normal.Y;
            float tangentY = contact.Normal.X;

            // Only relative movement along the surface causes friction
            float relativeTangent =
                (b.Velocity.X - a.Velocity.X) * tangentX +
                (b.Velocity.Y - a.Velocity.Y) * tangentY;

            float totalInverseMass = a.InverseMass + b.InverseMass;
            if (totalInverseMass == 0) return; // Bodies are static

            float frictionImpulse = -relativeTangent / totalInverseMass;

            float maxFriction = FrictionCoefficient * Math.Abs(impulse);
            frictionImpulse = Math.Clamp(frictionImpulse, -maxFriction, maxFriction);

            // Apply friction
            a.Velocity.X -= frictionImpulse * tangentX * a.InverseMass;
            a.Velocity.Y -= frictionImpulse * tangentY * a.InverseMass;
            b.Velocity.X += frictionImpulse * tangentX * b.InverseMass;
            b.Velocity.Y += frictionImpulse * tangentY * b.InverseMass;
        }
    }
}
