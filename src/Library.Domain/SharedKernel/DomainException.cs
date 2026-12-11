namespace Library.Domain.SharedKernel;

/// <summary>Порушення бізнес-правила (інваріанту) доменної моделі.</summary>
public class DomainException(string message) : Exception(message);
