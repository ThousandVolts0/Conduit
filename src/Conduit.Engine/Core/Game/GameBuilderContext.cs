using System;
using System.Collections.Generic;
using System.Text;

namespace Conduit.Engine.Core.Game
{
    public class GameBuilderContext
    {
        public Dictionary<string, Scene> Scenes { get; set; } = new();
        public string StartSceneId { get; set; } = "";
    }
}
