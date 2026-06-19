using eKyc.API.CustomException;
using Npgsql;
using RabbitMQ.Client.Exceptions;
using Serilog;
using System.Net;
using System.Net.Sockets;

namespace eKyc.API.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public GlobalExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (SocketException ex)
            {
                Log.Error(ex, "Database host unreachable. Type: {ExceptionType}, InnerType: {InnerExceptionType}", ex.GetType().FullName, ex.InnerException?.GetType().FullName);
                httpContext.Response.StatusCode = (int)HttpStatusCode.ServiceUnavailable;
                //await httpContext.Response.WriteAsync("Database unavailable.");
                httpContext.Response.ContentType = "application/json";
                await httpContext.Response.WriteAsJsonAsync(new
                {
                    success = false,
                    message = "Database unavailable.",
                    CorrelationId = httpContext.Items["CorrelationId"]?.ToString(),
                });
            }
            catch (NpgsqlException ex)
            {
                Log.Error(ex, "Database connection error occurred.");
                httpContext.Response.StatusCode = (int)HttpStatusCode.ServiceUnavailable;
                //await httpContext.Response.WriteAsync("Database unavailable.");
                httpContext.Response.ContentType = "application/json";
                await httpContext.Response.WriteAsJsonAsync(new
                {
                    success = false,
                    message = "Database unavailable.",
                    CorrelationId = httpContext.Items["CorrelationId"]?.ToString(),
                });
            }
            catch (BrokerUnreachableException ex)
            {
                Log.Error(ex, "Message broker unreachable. Type: {ExceptionType}, InnerType: {InnerExceptionType}", ex.GetType().FullName,
                                                                                                       ex.InnerException?.GetType().FullName);
                httpContext.Response.StatusCode = (int)HttpStatusCode.ServiceUnavailable;
                httpContext.Response.ContentType = "application/json";
                await httpContext.Response.WriteAsJsonAsync(new
                {
                    success = false,
                    message = "Message broker unreachable.",
                    CorrelationId = httpContext.Items["CorrelationId"]?.ToString(),
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                Log.Error(ex, "Unauthorized access attempt. Type: {ExceptionType}, InnerType: {InnerExceptionType}", ex.GetType().FullName, ex.InnerException?.GetType().FullName);
                httpContext.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                httpContext.Response.ContentType = "application/json";
                await httpContext.Response.WriteAsJsonAsync(new
                {
                    success = false,
                    message = "Unauthorized.",
                    CorrelationId = httpContext.Items["CorrelationId"]?.ToString(),
                });
            }
            catch (UserAlreadyExistsException ex)
            {
                Log.Error(ex, "User already exists.");
                httpContext.Response.StatusCode = (int)HttpStatusCode.Conflict;
                httpContext.Response.ContentType = "application/json";
                await httpContext.Response.WriteAsJsonAsync(new
                {
                    success = false,
                    message = ex.Message,
                    CorrelationId = httpContext.Items["CorrelationId"]?.ToString(),
                });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unhandled exception. Type: {ExceptionType}, InnerType: {InnerExceptionType}", ex.GetType().FullName,
                                                                                                       ex.InnerException?.GetType().FullName);
                httpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                httpContext.Response.ContentType = "application/json";
                await httpContext.Response.WriteAsJsonAsync(new
                {
                    success = false,
                    message = "An unexpected error occurred.",
                    CorrelationId = httpContext.Items["CorrelationId"]?.ToString(),
                });
            }
        }
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class GlobalExceptionMiddlewareExtensions
    {
        public static IApplicationBuilder UseGlobalExceptionMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<GlobalExceptionMiddleware>();
        }
    }
}
