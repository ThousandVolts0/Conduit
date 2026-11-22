using Conduit.Engine.Content;
using Conduit.Engine.Graphics.Materials;
using System.Diagnostics.CodeAnalysis;

namespace Conduit.Engine.Components
{
    public sealed class Renderer : Component
    {
        public required Mesh Mesh { get; init; }
        public Material? Material { get; init; }

        [SetsRequiredMembers]
        public Renderer(Mesh mesh, Material? material = null)
        {
            Mesh = mesh;
            Material = material;
        }

        public Renderer() { }
    }
}
