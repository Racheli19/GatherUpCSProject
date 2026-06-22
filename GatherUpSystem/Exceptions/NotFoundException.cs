namespace GatherUp.core.Exceptions
{
    public class NotFoundException : Exception
    {
        public NotFoundException(string entityName, int id)
            : base($"{entityName} with Id={id} was not found.") { }
    }
}
