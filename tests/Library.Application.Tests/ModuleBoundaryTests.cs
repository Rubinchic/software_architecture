using System.Reflection;
using Library.Application.Catalog;
using Library.Domain.Catalog;

namespace Library.Application.Tests;

/// <summary>
/// Межі модулів (bounded context) усередині моноліту. Модулі розділені лише просторами імен,
/// тому правила взаємодії перевіряються тестом: Lending бачить Catalog тільки через опублікований контракт.
/// </summary>
public class ModuleBoundaryTests
{
    private static readonly Assembly[] Assemblies = [typeof(Book).Assembly, typeof(ICatalogService).Assembly];

    private const BindingFlags All =
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    private static IEnumerable<Type> Expand(Type t) =>
        t.IsGenericType ? t.GetGenericArguments().SelectMany(Expand).Prepend(t) : [t];

    /// <summary>Усі типи, які згадує клас: поля, конструктори, методи, базовий тип та інтерфейси.</summary>
    private static IEnumerable<Type> Dependencies(Type type) =>
        type.GetFields(All).Select(f => f.FieldType)
            .Concat(type.GetConstructors(All).SelectMany(c => c.GetParameters()).Select(p => p.ParameterType))
            .Concat(type.GetMethods(All).SelectMany(m => m.GetParameters().Select(p => p.ParameterType).Append(m.ReturnType)))
            .Concat(type.GetInterfaces())
            .Append(type.BaseType ?? typeof(object))
            .SelectMany(Expand);

    private static List<string> Violations(string fromModule, string toModule, string? allowed = null) =>
        Assemblies.SelectMany(a => a.GetTypes())
            .Where(t => t.Namespace?.Contains($".{fromModule}") == true)
            .SelectMany(t => Dependencies(t)
                .Where(d => d.Namespace?.Contains($".{toModule}") == true)
                .Where(d => allowed is null || d.Namespace?.StartsWith(allowed) != true)
                .Select(d => $"{t.Name} -> {d.FullName}"))
            .Distinct()
            .ToList();

    private static void AssertNoViolations(List<string> violations) =>
        Assert.True(violations.Count == 0, "Порушено межі модулів:\n" + string.Join("\n", violations));

    [Fact]
    public void Lending_uses_catalog_only_through_published_contract() =>
        AssertNoViolations(Violations("Lending", "Catalog", allowed: "Library.Application.Catalog.Contracts"));

    [Fact]
    public void Catalog_does_not_depend_on_lending() =>
        AssertNoViolations(Violations("Catalog", "Lending"));
}
