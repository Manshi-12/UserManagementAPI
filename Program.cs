using UserManagementAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
var app = builder.Build();

[cite_start]// 1. Error-handling middleware (First) 
app.UseExceptionHandler(err => err.Run(async ctx => {
    ctx.Response.StatusCode = 500;
    [cite_start]await ctx.Response.WriteAsJsonAsync(new { error = "Internal server error." }); [cite: 53]
}));

[cite_start]// 2. Authentication middleware (Next) 
app.Use(async (context, next) => {
    if (!context.Request.Headers.ContainsKey("X-Auth-Token")) {
        [cite_start]context.Response.StatusCode = 401; [cite: 55]
        await context.Response.WriteAsJsonAsync(new { error = "Unauthorized" });
        return;
    }
    await next();
});

[cite_start]// 3. Logging middleware (Last) 
app.Use(async (context, next) => {
    [cite_start]Console.WriteLine($"Log: {context.Request.Method} {context.Request.Path}"); [cite: 50]
    await next();
});

app.MapControllers();
app.Run();