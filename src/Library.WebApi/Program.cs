using Library.Application;
using Library.Infrastructure;
using Library.Infrastructure.Persistence;
using Library.WebApi.Middleware;
using Library.WebApi.Validation;

var builder = WebApplication.CreateBuilder(args);

// Перевірка графа залежностей під час старту в усіх середовищах, а не лише в Development:
// відсутня реєстрація або Scoped усередині Singleton - помилка одразу, а не на першому запиті
builder.Host.UseDefaultServiceProvider(options =>
{
    options.ValidateScopes = true;
    options.ValidateOnBuild = true;
});

builder.Services
    .AddApplication()
    .AddInfrastructure();

// Валідацію виконує FluentValidation; вбудоване неявне [Required] для non-nullable рядків вимкнено,
// щоб усі повідомлення про помилки мали один формат і одну мову
builder.Services.AddControllers(options =>
{
    options.Filters.Add<FluentValidationFilter>();
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();

var app = builder.Build();

await app.Services.InitializeDatabaseAsync();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.MapControllers();

await app.RunAsync();

// Для інтеграційних тестів (WebApplicationFactory<Program>)
public partial class Program;
