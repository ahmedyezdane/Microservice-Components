namespace Components.Framework.DDD;

public abstract class BaseValueObject<TValueObject> : IEquatable<TValueObject>
{
    public bool Equals(TValueObject? other)
    {
        return ObjectIsEqual(other);
    }

    public abstract bool ObjectIsEqual(TValueObject otherObject);

    public static bool operator ==(BaseValueObject<TValueObject>? right, BaseValueObject<TValueObject>? left)
    {
        if (ReferenceEquals(right, null) && ReferenceEquals(left, null))
            return true;
        if (ReferenceEquals(right, null) || ReferenceEquals(left, null))
            return false;
        return right.Equals(left);
    }
    public static bool operator !=(BaseValueObject<TValueObject> right, BaseValueObject<TValueObject> left)
    {
        return !(right == left);
    }
}
