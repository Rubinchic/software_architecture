namespace Library.Application.Common;

public sealed class NotFoundException(string entity, object id)
    : Exception($"{entity} з ідентифікатором {id} не знайдено.");
