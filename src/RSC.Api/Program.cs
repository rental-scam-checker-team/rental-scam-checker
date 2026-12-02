using Microsoft.OpenApi.Models;
using RSC.Classes;

var builder = WebApplication.CreateBuilder(args);

// Tell the middle layer where the database is (appsettings.json -> ConnectionStrings:RSC)
DbSettings.ConnectionString = builder.Configuration.GetConnectionString("RSC") ?? DbSettings.ConnectionString;

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // Adds the Authorize button: log in with POST /api/auth/login, then paste the token
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        Description = "Log in with POST /api/auth/login and paste the token from the answer here."
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

// Allow the React dev server (Vite, port 5173) to call this API
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("Frontend");

// RSC-54: POST, PUT and DELETE need a valid login token. GET stays open, so the risk report still loads.
app.Use(async (context, next) =>
{
    var request = context.Request;
    if (ApiLock.NeedsLogin(request.Method, request.Path.Value ?? ""))
    {
        string? token = ApiLock.ReadToken(request.Headers.Authorization);
        if (!AdminTokens.IsValid(token))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = ApiLock.LoginMessage, message = ApiLock.LoginMessage });
            return;
        }
    }

    await next();
});

app.UseAuthorization();
app.MapControllers();

app.Run();
