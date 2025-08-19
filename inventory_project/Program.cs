using BLL.Services;
using DAL.Repository;
using Shared.Database;
using Shared.Rabbitmq;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IConnectionFactory, ConnectionFactory>();

builder.Services.AddSingleton<IConfiguration>(builder.Configuration);


// register service 
builder.Services.AddScoped<IOrderService, OrderServices>();
builder.Services.AddScoped<RabbitmqProducer>();
builder.Services.AddScoped<RabbitmqConsumer>();

//register reposmethod
builder.Services.AddScoped<IOrderRepository, OrderRepository>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
