using Conduit.Engine.Components;
using Conduit.Engine.Mathematics;
using Microsoft.Extensions.Logging;
using Silk.NET.Core.Native;
using System;
using System.Collections.Generic;
using System.Text;

namespace Conduit.Engine.Physics
{
    public class ContactGenerator
    {
        private readonly ILogger<ContactGenerator> _logger;

        public ContactGenerator(ILogger<ContactGenerator> logger)
        {
            _logger = logger;
        }

        public bool TryGetContact(Collider a, Collider b, out Contact contact)
        {
            // Overlap on x axis
            float dx = b.WorldBounds.Center.X - a.WorldBounds.Center.X;
            float overlapX = (a.WorldBounds.HalfExtents.X + b.WorldBounds.HalfExtents.X) - Math.Abs(dx);
            if (overlapX <= 0)
            {
                contact = default;
                return false;
            }
            
            // Overlap on y axis
            float dy = b.WorldBounds.Center.Y - a.WorldBounds.Center.Y;
            float overlapY = (a.WorldBounds.HalfExtents.Y + b.WorldBounds.HalfExtents.Y) - Math.Abs(dy);
            if (overlapY <= 0)
            {
                contact = default;
                return false;
            }

            // Minimum seperation axis
            float normalX, normalY, depth;
            if (overlapX < overlapY)
            {
                normalX = dx < 0 ? -1 : 1;
                normalY = 0;
                depth = overlapX;
            }
            else
            {
                normalX = 0;
                normalY = dy < 0 ? -1 : 1;
                depth = overlapY;
            }

            contact = new Contact()
            {
                Normal = new Vector2(normalX, normalY),
                Depth = depth
            };
            return true;
        }
    }
}
