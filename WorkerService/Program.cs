using Shared.Database;
using Shared.Rabbitmq;
using WorkerService;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();
builder.Services.AddSingleton<IConnectionFactory, ConnectionFactory>();
builder.Services.AddSingleton<RabbitmqConsumer>();
builder.Services.AddSingleton<IProductRepo, ProductRepo>();
var host = builder.Build();
host.Run();
