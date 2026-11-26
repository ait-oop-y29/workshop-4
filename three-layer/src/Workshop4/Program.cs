using Itmo.Dev.Platform.Common.Extensions;
using Workshop4.Application;
using Workshop4.Infrastructure.Persistence;
using Workshop4.Presentation.Http;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddPlatform(platform => platform.WithSystemTextJsonConfiguration());

builder.Services
    .AddApplication()
    .AddInfrastructurePersistence()
    .AddPresentationHttp();

builder.Services.AddSwaggerGen().AddEndpointsApiExplorer();

WebApplication app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
