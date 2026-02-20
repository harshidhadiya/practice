namespace WEBAPPLICATION2.Middleware
{
    public class First : IEndpointFilter
    {
        private readonly ILogger _logger;
        public First(ILogger<First> logger)
        {
            this._logger=logger;
        }
        public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {

            _logger.LogTrace("guys we enterd the  our custom dependency injection here okay ");
            var result=await next(context);
            return result;

        }
    }
}