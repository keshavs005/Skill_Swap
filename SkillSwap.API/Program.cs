using SkillSwap.Application.Exceptions;
using SkillSwap.Infrastructure;
using SkillSwap.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSkillSwapInfrastructure(builder.Configuration);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SkillSwapDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
{
    var exception = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()?.Error;
    var logger = context.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger("SkillSwap.ExceptionHandler");
    context.Response.ContentType = "application/problem+json";
    if (exception is DbUpdateConcurrencyException)
    {
        logger.LogWarning(exception, "Database concurrency conflict while processing {RequestPath}.", context.Request.Path);
        context.Response.StatusCode = StatusCodes.Status409Conflict;
        await context.Response.WriteAsJsonAsync(new { error = "The booking or credit balance changed while you were processing it. Refresh and try again." });
        return;
    }

    context.Response.StatusCode = exception is BusinessRuleException ? StatusCodes.Status400BadRequest : StatusCodes.Status500InternalServerError;
    await context.Response.WriteAsJsonAsync(new { error = exception is BusinessRuleException ? exception.Message : "An unexpected error occurred." });
}));
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
