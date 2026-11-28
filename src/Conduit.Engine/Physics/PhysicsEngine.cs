using Conduit.Engine.Components;
using Conduit.Engine.Mathematics;

namespace Conduit.Engine.Physics
{
    public class PhysicsEngine
    {
        private readonly List<Rigidbody> _bodies = new();
        private readonly List<Rigidbody> _pendingBodies = new();
        private readonly BodyIntegrator _integrator;
        private readonly ContactGenerator _generator;
        private readonly ContactResolver _resolver;
        private bool _bodiesDirty = false;

        public PhysicsEngine(BodyIntegrator integrator, ContactGenerator generator, ContactResolver resolver)
        {
            _integrator = integrator;
            _generator = generator;
            _resolver = resolver;
        }

        public void CollectRigidbodies(IReadOnlyList<Rigidbody> bodies)
        {
            _pendingBodies.AddRange(bodies);
            _bodiesDirty = true;
        }

        public void Tick(float fixedDt)
        {
            ApplyPendingRigidbodies();

            _integrator.Integrate(_bodies, fixedDt);
            UpdateWorldBounds();

            List<Contact> contacts = GatherContacts();
            ResolveContacts(contacts);
        }

        private void ResolveContacts(List<Contact> contacts)
        {
            foreach (Contact contact in contacts)
                _resolver.Resolve(contact.BodyA, contact.BodyB, contact);
        }

        private List<Contact> GatherContacts()
        {
            List<Contact> contacts = new();
            for (int i = 0; i < _bodies.Count; i++)
            {
                for (int j = i + 1; j < _bodies.Count; j++)
                {
                    if (!_bodies[i].Entity.HasDerivedComponent<Collider>() || !_bodies[j].Entity.HasDerivedComponent<Collider>())
                        continue;

                    Collider a = _bodies[i].Entity.GetDerivedComponent<Collider>()!;
                    Collider b = _bodies[j].Entity.GetDerivedComponent<Collider>()!;

                    bool success = _generator.TryGetContact(a, b, out Contact contact);
                    if (!success) continue;

                    contact.BodyA = _bodies[i];
                    contact.BodyB = _bodies[j];
                    contacts.Add(contact);
                }
            }

            return contacts;
        }

        private void UpdateWorldBounds()
        {
            foreach (Rigidbody body in _bodies.Where(x =>
                x.Entity.HasComponent<Collider>() &&
                x.Entity.HasComponent<Transform>()))
            {
                Collider collider = body.Entity.GetComponent<Collider>()!;
                Transform transform = body.Entity.GetComponent<Transform>()!;

                // Scale
                Vector2 scaledMin = collider.LocalBounds.Min * transform.Scale;
                Vector2 scaledMax = collider.LocalBounds.Max * transform.Scale;

                Bounds newBounds = new()
                {
                    Min = new(
                        Math.Min(scaledMin.X, scaledMax.X), 
                        Math.Min(scaledMin.Y, scaledMax.Y)),

                    Max = new(
                        Math.Max(scaledMin.X, scaledMax.X),
                        Math.Max(scaledMin.Y, scaledMax.Y))
                };

                // no rotation for now

                // Position
                newBounds.Min = new(
                    newBounds.Min.X + transform.Position.X,
                    newBounds.Min.Y + transform.Position.Y);

                newBounds.Max = new(
                    newBounds.Max.X + transform.Position.X,
                    newBounds.Max.Y + transform.Position.Y);

                collider.WorldBounds = newBounds;
            }
        }

        private void ApplyPendingRigidbodies()
        {
            if (!_bodiesDirty) return;

            _bodies.Clear();
            _bodies.AddRange(_pendingBodies);
            _pendingBodies.Clear();

            _bodiesDirty = false;
        }
    }
}
