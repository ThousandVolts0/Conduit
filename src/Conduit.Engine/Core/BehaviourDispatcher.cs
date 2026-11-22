using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Conduit.Engine.Core
{
    public class BehaviourDispatcher
    {
        private readonly BehaviourRegistry _registry;
        private readonly ILogger<BehaviourDispatcher> _logger;

        public BehaviourDispatcher(BehaviourRegistry registry, ILogger<BehaviourDispatcher> behaviourLogger)
        {
            _registry = registry;
            _logger = behaviourLogger;
        }
        
        public void Start()
        {
            for (int i = _registry.StartMethods.Count - 1; i >= 0; i--) // Reverse for loop to not crash when switching scenes
                _registry.StartMethods[i].Invoke();
        }

        public void Update(float dt)
        {
            for (int i = _registry.UpdateMethods.Count - 1; i >= 0; i--) // Reverse for loop to not crash when switching scenes
                _registry.UpdateMethods[i].Invoke(dt);
        }

        public void Tick(float fixedDt)
        {
            for (int i = _registry.TickMethods.Count - 1; i >= 0; i--) // Reverse for loop to not crash when switching scenes
                _registry.TickMethods[i].Invoke(fixedDt);
        }
    }
}
