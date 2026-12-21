using Backlog.Api.Accessors;
using Backlog.Api.Data;
using Backlog.Api.Managers;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Register the DbContext and point EF at Postgres
builder.Services.AddDbContext<BacklogDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<IBacklogAccessor, BacklogAccessor>();
builder.Services.AddScoped<IBacklogManager, BacklogManager>();
builder.Services.AddCors(o => o.AddPolicy("Frontend", p =>
    p.WithOrigins("http://localhost:8100", "http://localhost:4200").AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<BacklogDbContext>().Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("Frontend");

var appPassword = app.Configuration["AppPassword"];
app.Use(async (context, next) => 
{
    // Let CORS preflights and the keep-awake ping through without a password
    if (HttpMethods.IsOptions(context.Request.Method) ||
        context.Request.Path.StartsWithSegments("/api/ping"))
    {
        await next();
        return;
    }

    if (string.IsNullOrEmpty(appPassword) ||
        context.Request.Headers["X-API-Key"] != appPassword)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return;
    }

    await next();
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapGet("/api/ping", () => "ok");   // never touches the database

app.Run();
