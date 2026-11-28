using Conduit.Engine.Attributes;
using Conduit.Engine.Components;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Conduit.Engine.Core
{
    public class BehaviourRegistry
    {
        private readonly List<Action<float>> _updateMethods = new();
        private readonly List<Action<float>> _tickMethods = new();
        private readonly List<Action> _startMethods = new();

        public IReadOnlyList<Action> StartMethods => _startMethods;
        public IReadOnlyList<Action<float>> UpdateMethods => _updateMethods;
        public IReadOnlyList<Action<float>> TickMethods => _tickMethods;

        public void CollectBehaviours(IReadOnlyList<Behaviour> behaviours)
        {
            // Clear previously registered methods
            _startMethods.Clear();
            _updateMethods.Clear();
            _tickMethods.Clear();

            foreach (Behaviour behaviour in behaviours)
                Load(behaviour);
        }
        
        private void Load(Behaviour behaviour)
        {
            BindingFlags flags = BindingFlags.Public 
                | BindingFlags.NonPublic 
                | BindingFlags.Instance;

            MethodInfo[] methods = behaviour.GetType().GetMethods(flags);

            MethodInfo[] startMethods = methods.Where(m =>
                HasAttribute<OnStartAttribute>(m) &&
                HasNoParameters(m))
                .ToArray();

            MethodInfo[] updateMethods = methods.Where(m =>
                HasAttribute<OnUpdateAttribute>(m) &&
                HasSingleParameterOfType<float>(m))
                .ToArray();

            MethodInfo[] tickMethods = methods.Where(m =>
                HasAttribute<OnTickAttribute>(m) &&
                HasSingleParameterOfType<float>(m))
                .ToArray();

            foreach (MethodInfo method in startMethods)
                _startMethods.Add(method.CreateDelegate<Action>(behaviour));

            foreach (MethodInfo method in updateMethods)
                _updateMethods.Add(method.CreateDelegate<Action<float>>(behaviour));

            foreach (MethodInfo method in tickMethods)
                _tickMethods.Add(method.CreateDelegate<Action<float>>(behaviour));
        }

        private bool HasSingleParameterOfType<T>(MethodInfo method) 
        {
            ParameterInfo[] parameters = method.GetParameters();
            return parameters.Length == 1 && parameters[0].ParameterType == typeof(T);
        }

        private bool HasNoParameters(MethodInfo method) => method.GetParameters().Length == 0;

        private bool HasAttribute<T>(MethodInfo method) where T : Attribute
        {
            return method.IsDefined(typeof(T), false);
        }
    }
}
