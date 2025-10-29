using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add Services to the container
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ***************************************************************
// If you are using JWTs (most common), you would add .AddJwtBearer() here:
builder.Services.AddAuthentication();
// .AddJwtBearer("Bearer", options => { /* ... configure token validation ... */ });
// ***************************************************************

builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);
builder.Services.AddOcelot(builder.Configuration);

var app = builder.Build();

// Custom welcome message for the root of the gateway
app.MapGet("/", () => "Welcome to the API Gateway!");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Common Middleware Order (Ensure the order is correct for security and CORS):
app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthentication();

// Ocelot middleware must be the last one to run (after UseAuthentication)

// With the following to properly await the middleware setup:
app.UseOcelot().Wait();
app.Run();







