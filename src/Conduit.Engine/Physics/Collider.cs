using Conduit.Engine.Components;
using System;
using System.Collections.Generic;
using System.Text;

namespace Conduit.Engine.Physics
{
    public abstract class Collider : Component
    {
        public Bounds LocalBounds { get; set; }
        internal Bounds WorldBounds { get; set; }
    }
}
