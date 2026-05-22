using System;
using Serilog.Context;

namespace PetConexaoAPI.Middleware
{
    public class CorrelationIdMiddleware
    {
        private readonly RequestDelegate _next;
        private const string CorrelationIdHeaderName = "X-Correlation-Id";

        public CorrelationIdMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var correlationId = context.Request.Headers.ContainsKey(CorrelationIdHeaderName)
                ? context.Request.Headers[CorrelationIdHeaderName].ToString()
                : GenerateCorrelationId();

            context.Items["CorrelationId"] = correlationId;
            context.Response.Headers.Add(CorrelationIdHeaderName, correlationId);

            using (LogContext.PushProperty("CorrelationId", correlationId))
            {
                await _next(context);
            }
        }

        private static string GenerateCorrelationId() => Guid.NewGuid().ToString("N");
    }

    // Para usar com Serilog
    public static class LogContextExtension
    {
        public static IDisposable PushProperty(string name, object value)
        {
            return Serilog.Context.LogContext.PushProperty(name, value);
        }
    }
}
