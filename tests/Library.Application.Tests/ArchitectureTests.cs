using System.Reflection;
using Library.Application.Catalog;
using Library.Domain.Catalog;
using Microsoft.AspNetCore.Mvc;

namespace Library.Application.Tests;

/// <summary>Доменні типи не повинні виходити за межі прикладного шару.</summary>
public class ArchitectureTests
{
    private static readonly Assembly Domain = typeof(Book).Assembly;
    private static readonly Assembly Application = typeof(ICatalogService).Assembly;
    private static readonly Assembly WebApi = typeof(Library.WebApi.Controllers.BooksController).Assembly;

    /// <summary>Розгортає Task&lt;T&gt;, IReadOnlyList&lt;T&gt;, Nullable&lt;T&gt; тощо до всіх вкладених типів.</summary>
    private static IEnumerable<Type> Expand(Type t) =>
        t.IsGenericType ? t.GetGenericArguments().SelectMany(Expand).Prepend(t) : [t];

    private static IEnumerable<string> DomainTypesUsedBy(Type type) =>
        type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
            .SelectMany(m => m.GetParameters().Select(p => p.ParameterType).Append(m.ReturnType)
                .SelectMany(Expand)
                .Where(t => t.Assembly == Domain)
                .Select(t => $"{type.Name}.{m.Name} -> {t.Name}"));

    [Fact]
    public void Application_services_expose_only_dtos()
    {
        var services = Application.GetExportedTypes()
            .Where(t => t.IsInterface && t.Name.EndsWith("Service"));

        Assert.Empty(services.SelectMany(DomainTypesUsedBy));
    }

    [Fact]
    public void Dtos_and_commands_do_not_reference_domain()
    {
        var dtos = Application.GetExportedTypes()
            .Where(t => t.Name.EndsWith("Dto") || t.Name.EndsWith("Command"))
            .ToList();

        Assert.NotEmpty(dtos);
        Assert.Empty(dtos.SelectMany(DomainTypesUsedBy));
    }

    [Fact]
    public void Controllers_work_only_with_dtos()
    {
        var controllers = WebApi.GetExportedTypes().Where(t => t.IsSubclassOf(typeof(ControllerBase)));

        Assert.Empty(controllers.SelectMany(DomainTypesUsedBy));
    }
}
