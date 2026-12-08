using System.Text.Json;
using LMS.Services.Categories;
using LMS.Services.Courses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace LMS.Middleware
{
    public sealed class ApiExceptionMiddleware
    {
        private static readonly JsonSerializerOptions JsonOptions =
            new(JsonSerializerDefaults.Web);

        private readonly RequestDelegate _next;
        private readonly ILogger<ApiExceptionMiddleware> _logger;

        public ApiExceptionMiddleware(
            RequestDelegate next,
            ILogger<ApiExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (DuplicateCategoryNameException exception)
            {
                _logger.LogWarning(exception, "A duplicate category name was submitted.");

                if (context.Response.HasStarted)
                {
                    throw;
                }

                await WriteProblemAsync(
                    context,
                    StatusCodes.Status409Conflict,
                    "Category name already exists.",
                    exception.Message);
            }

            catch (InvalidCourseReferenceException exception)
            {
                _logger.LogWarning(
                    exception,
                    "Course creation was rejected because a reference was invalid.");

                if (context.Response.HasStarted)
                {
                    throw;
                }

                await WriteProblemAsync(
                    context,
                    StatusCodes.Status400BadRequest,
                    "Invalid course reference.",
                    "The selected category or instructor is invalid.");
            }


            catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "An unhandled exception occurred.");

                if (context.Response.HasStarted)
                {
                    throw;
                }

                await WriteProblemAsync(
                    context,
                    StatusCodes.Status500InternalServerError,
                    "An unexpected error occurred.",
                    "The server encountered an unexpected error.");
            }
        }

        private static Task WriteProblemAsync(
            HttpContext context,
            int statusCode,
            string title,
            string detail)
        {
            context.Response.Clear();
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/problem+json";

            var problem = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = context.Request.Path
            };

            return JsonSerializer.SerializeAsync(
                context.Response.Body,
                problem,
                JsonOptions,
                context.RequestAborted);
        }
    }
}