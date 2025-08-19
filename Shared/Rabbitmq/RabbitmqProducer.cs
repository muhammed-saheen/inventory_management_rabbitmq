using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;
namespace Shared.Rabbitmq
{
    

    public class RabbitmqProducer(IConfiguration _conf)
    {
        public void Produce(Guid productid, int quantity)
        {
          
            var factory = new ConnectionFactory()
            {
                HostName = _conf["RabbitMq:Hostname"],
                UserName = _conf["RabbitMq:Username"],
                Password = _conf["RabbitMq:Password"],
            };

            using var connection = factory.CreateConnection();
            using var channel = connection.CreateModel();

            channel.QueueDeclare("orders", durable: true, exclusive: false, autoDelete: false);

            var messageObj = new { ProductId = productid, Quantity = quantity };
            var messageJson = JsonSerializer.Serialize(messageObj);
            var body = Encoding.UTF8.GetBytes(messageJson);

            channel.BasicPublish(exchange: "", routingKey: "orders", basicProperties: null, body: body);
        }
    }

}

