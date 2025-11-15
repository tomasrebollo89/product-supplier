using Microsoft.AspNetCore.Mvc;
using ProductSupplier.API.Controllers.ExceptionHandling;
using ProductSupplier.Application;
using ProductSupplier.Infrastructure;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices();

builder.Services.AddControllers();

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseExceptionHandler("/error");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Map("/error", (HttpContext context, IHostEnvironment env, ILogger<Program> logger) =>
{
    // Obtain the exception caught by the middleware
    var exceptionHandlerPathFeature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>();
    
    // ex is the original thrown exception
    var ex = exceptionHandlerPathFeature?.Error;

    if (ex != null)
    {
        logger.LogError(ex, "Exception caught: {Path}", exceptionHandlerPathFeature?.Path);
    }

    return ExceptionHandler.HandleException(ex!, context, env);
}).ExcludeFromDescription();

app.Run();
