using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Tutorias.Domain.Entities;

namespace Tutorias.Web.Filters;

public sealed class FormExceptionFilter : IActionFilter, IExceptionFilter
{
    public void OnActionExecuting(ActionExecutingContext context) => context.HttpContext.Items[typeof(FormExceptionFilter)] = context.ActionArguments.Values.FirstOrDefault(value => value is not CancellationToken);
    public void OnActionExecuted(ActionExecutedContext context) { }

    public void OnException(ExceptionContext context)
    {
        if (context.Exception is not DomainException error || context.ActionDescriptor is not ControllerActionDescriptor descriptor || !typeof(Controller).IsAssignableFrom(descriptor.ControllerTypeInfo) || !context.HttpContext.Request.HasFormContentType)
            return;

        context.ModelState.AddModelError(string.Empty, error.Message);
        var metadata = context.HttpContext.RequestServices.GetRequiredService<IModelMetadataProvider>();
        var model = context.HttpContext.Items[typeof(FormExceptionFilter)];
        context.Result = new ViewResult { ViewData = new ViewDataDictionary(metadata, context.ModelState) { Model = model } };
        context.ExceptionHandled = true;
    }
}
