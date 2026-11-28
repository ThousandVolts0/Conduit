using Conduit.Engine.Components;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Conduit.Engine.Physics
{
    public class BodyIntegrator
    {
        private const float Gravity = -9.82f;
        private readonly ILogger<BodyIntegrator> _logger;

        public BodyIntegrator(ILogger<BodyIntegrator> logger)
        {
            _logger = logger;
        }

        public void Integrate(List<Rigidbody> bodies, float fixedDt)
        {
            foreach (Rigidbody body in bodies)
            {
                if (body.InverseMass == 0) continue; // Static body
                if (!body.Entity.HasComponent<Transform>())
                {
                    _logger.LogError($"Rigidbody of entity '{body.Entity.Name}' has no transform component");
                    continue;
                }

                body.Velocity.Y += (Gravity * body.GravityScale) * fixedDt;

                Transform transform = body.Entity.GetComponent<Transform>()!;

                transform.Position.X += body.Velocity.X * fixedDt;
                transform.Position.Y += body.Velocity.Y * fixedDt;
            }
        }
    }
}
