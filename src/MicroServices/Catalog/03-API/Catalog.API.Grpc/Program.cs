using Catalog.API.Grpc.Services;
using ProtoBuf.Grpc.Server;
using Catalog.Infrastructure;
using Framework.Extensions;
using Catalog.ApplicationServices;
using Catalog.Infrastructure.Data;
using SharedKernel.Messaging.Extensions;
using Catalog.API.Grpc;
using Framework.Interceptors;
using Microsoft.AspNetCore.Mvc.Filters;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddCodeFirstGrpc();
builder.Services.AddSingleton<ExceptionInterceptor>();
builder.Services.AddGrpc(config =>
{
    config.Interceptors.Add<ExceptionInterceptor>();
});
builder.Services.AddCatalogApplicationServices();
builder.Services.AddCatalogInfrastructureServices(builder.Configuration);
builder.Host.AddSerilogService("CatalogApp");
builder.Services.AddMessagingServices();
builder.Services.AddRedisServices(builder.Configuration);
builder.Services.AddProblemDetails();


var app = builder.Build();
app.UseExceptionHandler();
app.UseSerilog();
// Configure the HTTP request pipeline.
app.MapGrpcService<BookGrpcSercvice>();
app.MapGrpcService<PubliserGrpcService>();
app.MapGrpcService<CategoryService>();
app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");
Initialize(app);

void Initialize(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
}

app.Run();

