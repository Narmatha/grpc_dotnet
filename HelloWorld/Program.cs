// See https://aka.ms/new-console-template for more information


using Grpc.Reflection;
using Grpc.Reflection.V1Alpha;

using MyApp.Services;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(5000, o => o.Protocols =
        Microsoft.AspNetCore.Server.Kestrel.Core.HttpProtocols.Http2);
});

builder.Services.AddGrpc();
builder.Services.AddGrpcReflection();
Console.WriteLine("Hello, World!");
var app = builder.Build();

app.MapGrpcService<GreeterService>();
app.MapGet("/", () => "Use a gRPC client to call the Greeter service.");

app.Run();

