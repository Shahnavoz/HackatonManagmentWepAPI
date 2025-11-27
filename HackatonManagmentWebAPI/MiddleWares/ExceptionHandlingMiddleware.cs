namespace HackatonManagmentWebAPI.MiddleWares;

public class ExceptionHandlingMiddleware(RequestDelegate next)
{
    public async Task Invoke(HttpContext context)
    {
        try
        {
            Console.WriteLine(context.Request.Method);
            await next(context);
            Console.WriteLine(context.Response.StatusCode);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            context.Response.StatusCode = 500;
            await context.Response.WriteAsync(e.Message);
        }
    }
}