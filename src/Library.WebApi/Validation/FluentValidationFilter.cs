using System.Text.Json;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace Library.WebApi.Validation;

/// <summary>
/// Автоматична валідація команд перед виконанням use-case.
/// Для кожного аргументу дії шукає зареєстрований валідатор його типу. Якщо правила порушено,
/// дія контролера не викликається, а клієнт отримує 400 ValidationProblemDetails з усіма помилками.
/// Власний фільтр замість FluentValidation.AspNetCore: той пакет більше не розвивається
/// і не підтримує асинхронні правила (MustAsync), потрібні для перевірок з доступом до БД.
/// </summary>
public sealed class FluentValidationFilter(ProblemDetailsFactory problemDetails) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var services = context.HttpContext.RequestServices;
        var ct = context.HttpContext.RequestAborted;

        foreach (var argument in context.ActionArguments.Values.OfType<object>())
        {
            var validatorType = typeof(IValidator<>).MakeGenericType(argument.GetType());
            if (services.GetService(validatorType) is not IValidator validator)
                continue;

            var result = await validator.ValidateAsync(new ValidationContext<object>(argument), ct);
            foreach (var error in result.Errors)
                // Ключ у тому ж регістрі, що й поле в JSON запиту: Title -> title
                context.ModelState.AddModelError(JsonNamingPolicy.CamelCase.ConvertName(error.PropertyName), error.ErrorMessage);
        }

        if (!context.ModelState.IsValid)
        {
            var details = problemDetails.CreateValidationProblemDetails(
                context.HttpContext, context.ModelState, StatusCodes.Status400BadRequest,
                title: "Дані запиту не пройшли валідацію");
            context.Result = new BadRequestObjectResult(details);
            return;
        }

        await next();
    }
}
