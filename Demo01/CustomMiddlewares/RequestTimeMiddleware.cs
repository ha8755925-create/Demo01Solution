using System.Diagnostics;

namespace Demo01.CustomMiddlewares
{
    public class RequestTimeMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestTimeMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            var Watch= Stopwatch.StartNew();
            await _next(context);
            Watch.Stop();
            Console.WriteLine(value:$"{context.Request.Path}--{Watch.ElapsedMilliseconds}ms");
        }
    }
}
