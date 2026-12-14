namespace PizzaMaker.Models
{
    public abstract class Entity : IEquatable<Entity>
    {
        public Guid Id { get; } = Guid.NewGuid();

        public bool Equals(Entity? other) => other != null && Id == other.Id;

        public override bool Equals(object? obj) => Equals(obj as Entity);
    }
}