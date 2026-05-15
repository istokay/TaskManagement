using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using TaskManagement.Exceptions;

namespace TaskManagement.Filter;

public class TaskNotFoundFilter : ExceptionFilterAttribute
{
    public override void OnException(ExceptionContext context)
    {
        if (context.Exception is TaskNotFoundException te)
        {
            context.Result = new ObjectResult(new
            {
                error = te.Message,
            })
            {
                StatusCode = 404
            };

            context.ExceptionHandled = true;
        }
    }
}