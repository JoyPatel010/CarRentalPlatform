namespace CarRental.ApiGateway.Middleware
{
    public class ApiKeyMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly string _apiKey;

        public ApiKeyMiddleware(RequestDelegate next, IConfiguration config)
        {
            _next = next;
            _apiKey = config.GetValue<string>("ApiKey")
                      ?? throw new InvalidOperationException(
                          "ApiKey is missing from appsettings.json");
        }

        public async Task InvokeAsync(HttpContext context)
        {
            
            if (!context.Request.Headers.TryGetValue("X-API-Key", out var providedKey))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(new
                {
                    error = "Unauthorized",
                    message = "API Key is not provided."
                });
                return;
            }

            // Check key value is right or not
            if (_apiKey != providedKey)
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(new
                {
                    error = "Unauthorized",
                    message = "You Entered Invalid API Key."
                });
                return;
            }

            // if Key is correct so forward to backend through YARP
            await _next(context);
        }
    }
}
