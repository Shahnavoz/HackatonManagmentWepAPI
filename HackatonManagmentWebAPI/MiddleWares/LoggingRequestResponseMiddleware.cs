namespace HackatonManagmentWebAPI.MiddleWares;

public class LoggingRequestResponseMiddleware(RequestDelegate next)
{
    public async Task Invoke(HttpContext context)
    {
        var went = $"Incoming Request: {context.Request.Method} {context.Request.Path}";
        Console.WriteLine(went);
        await next(context);
        var came = $"Outgoing Response: {context.Response.StatusCode} {context.Response.ContentType}";
        Console.WriteLine(came);
        var logLine = went + "; " + came;
        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Logs", "MyLogs.txt");
        File.AppendAllText(filePath, logLine);
        Console.WriteLine();
    }
}