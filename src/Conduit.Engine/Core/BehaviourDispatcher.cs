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
            foreach (var startMethod in _registry.StartMethods)
                startMethod.Invoke();
        }

        public void Update(float dt)
        {
            foreach (var updateMethod in _registry.UpdateMethods)
                updateMethod.Invoke(dt);
        }

        public void Tick(float fixedDt)
        {
            foreach (var tickMethod in _registry.TickMethods)
                tickMethod.Invoke(fixedDt);
        }
    }
}
