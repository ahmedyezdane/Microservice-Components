namespace Components.Framework.DDD;

public abstract class BaseEntity<T>
{
    public T Id { get; set; }
}

public abstract class BaseEntity : BaseEntity<int> { }