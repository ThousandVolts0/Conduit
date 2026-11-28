using Conduit.Engine.Mathematics;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Conduit.Engine.Physics
{
    public sealed class BoxCollider : Collider
    {
        public BoxCollider(Vector2 size)
        {
            LocalBounds = new Bounds(
                new Vector2(-size.X, -size.Y) / 2f, 
                size / 2f);
        }

        public BoxCollider()
        {
            LocalBounds = new Bounds()
            {
                Min = new(-0.5f, -0.5f),
                Max = new(0.5f, 0.5f)
            };
        }

        public BoxCollider(Vector2 size, Vector2 offset)
        {
            LocalBounds = new Bounds(
                offset - size / 2f,
                offset + size / 2f
            );
        }
    }
}
