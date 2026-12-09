using Brechosfera.Api;
using Brechosfera.Application;
using Brechosfera.Infrastructure;
using Brechosfera.Infrastructure.Data.Seed;
using Brechosfera.Infrastructure.Security;

var builder = WebApplication.CreateBuilder(args);

//UnhandledException

builder.Services
    .AddApplication(builder.Configuration)
    .AddOpenTelemetry(builder.Configuration, builder.Logging)
    .AddInfrastructure(builder.Configuration)
    .AddPersistence(builder.Configuration)
    .AddAuth(builder.Configuration)
    .AddApi();

var app = builder.Build();

await DatabaseSeeder.SeedAsync(app.Services);

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapControllers();

app.Run();