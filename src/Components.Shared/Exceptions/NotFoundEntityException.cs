namespace Components.Shared.Exceptions;

public class NotFoundEntityException : DomainException
{
    public NotFoundEntityException(string entityName) : base($"Can't find Any {entityName} by given Id!")
    {
    }
}