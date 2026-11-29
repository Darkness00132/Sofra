using Microsoft.AspNetCore.Mvc;
using Sofra.Api.Middleware;
using System.Diagnostics;

namespace Sofra.Api.Helper;

public static class ApiErrorResponseFactory
{
    public static ProblemDetails Create(
        HttpContext context,
        int status,
        string title,
        string code,
        string? detail,
        IDictionary<string, string[]>? errors = null)
    {
        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,

            Detail =
                status >= StatusCodes.Status500InternalServerError
                    ? "An unexpected error occurred."
                    : detail,

            Instance = $"{context.Request.Method} {context.Request.Path}",
        };

        problem.Extensions["code"] = code;

        problem.Extensions["traceId"] = Activity.Current?.Id ?? context.TraceIdentifier;

        if (errors is { Count: > 0 })
            problem.Extensions["errors"] = errors;

        return problem;
    }
}


