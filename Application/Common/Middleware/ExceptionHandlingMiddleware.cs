using System.Net;
using System.Text;
using System.Text.Json;
using Application.Common.Exceptions;
using Domain.Entities;
using Domain.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Application.Common.Middleware;

public class ExceptionHandlingMiddleware(
    RequestDelegate next,
    IServiceScopeFactory scopeFactory,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            context.Request.EnableBuffering();

            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        string? requestBody;
        context.Request.Body.Position = 0;
        using (var reader = new StreamReader(
                   context.Request.Body,
                   Encoding.UTF8,
                   false,
                   leaveOpen: true))
        {
            requestBody = await reader.ReadToEndAsync();

            context.Request.Body.Position = 0;
        }

        using var scope = scopeFactory.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IExceptionJournalRepository>();

        var journal = new ExceptionJournal
        {
            Type = ex.GetType().Name,
            Message = ex.Message,
            StackTrace = ex.StackTrace,
            RequestPath = context.Request.Path,
            QueryParams = context.Request.QueryString.Value,
            BodyParams = requestBody,
            ResponseStatus = context.Response.StatusCode
        };

        await repository.AddAndSaveChangesAsync(journal);

        string responseJson;
        if (ex is SecureException)
            responseJson = JsonSerializer.Serialize(new
            {
                type = journal.Type,
                id = journal.EventId,
                data = new { message = ex.Message }
            });
        else
            responseJson = JsonSerializer.Serialize(new
            {
                type = journal.Type,
                id = journal.Id,
                data = new
                {
                    message = $"Internal server error ID = {journal.EventId}. ExceptionMessage: {ex.Message}",
                    stackTrace = ex.StackTrace
                }
            });

        logger.LogError(ex, "Exception caught. EventId: {EventId}", journal.EventId);

        await context.Response.WriteAsync(responseJson);
    }
}