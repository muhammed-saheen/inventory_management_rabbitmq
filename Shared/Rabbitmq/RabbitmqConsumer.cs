using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace Shared.Rabbitmq
{
    public class RabbitmqConsumer
    {
        private readonly ConnectionFactory _factory;
        private IConnection _connection;
        private IModel _channel;
        private readonly string _queueName = "orders";

        // Event that Worker subscribes to
        public event Func<OrderMessage, Task> OnOrderRecieved;

        public RabbitmqConsumer(IConfiguration config)
        {
            _factory = new ConnectionFactory()
            {
                HostName = config["RabbitMQ:HostName"], // example: "localhost"
                UserName = config["RabbitMQ:UserName"], // optional if using default guest
                Password = config["RabbitMQ:Password"]
            };
        }

        public void StartConsuming()
        {
            _connection = _factory.CreateConnection();
            _channel = _connection.CreateModel();

            // Ensure the queue exists
            _channel.QueueDeclare(
                queue: _queueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null);

            var consumer = new EventingBasicConsumer(_channel);

            consumer.Received += (sender, ea) =>
            {
                Task.Run(async () =>
                {
                    try
                    {
                        var body = ea.Body.ToArray();
                        var json = Encoding.UTF8.GetString(body);
                        var order = JsonSerializer.Deserialize<OrderMessage>(json);

                        if (order != null && OnOrderRecieved != null)
                        {
                            await OnOrderRecieved(order);
                        }

                        // Acknowledge after success
                        _channel.BasicAck(ea.DeliveryTag, multiple: false);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Consumer error: {ex.Message}");
                        _channel.BasicNack(ea.DeliveryTag, multiple: false, requeue: true);
                    }
                });
            };


            // Start consuming
            _channel.BasicConsume(queue: _queueName,
                                 autoAck: false,
                                 consumer: consumer);
        }
    }
}
