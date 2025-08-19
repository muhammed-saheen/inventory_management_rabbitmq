using Shared.Rabbitmq;

namespace WorkerService
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly RabbitmqConsumer _consumer;
        private readonly IProductRepo _orderRepo;
        public Worker(ILogger<Worker> logger, RabbitmqConsumer consumer, IProductRepo repo)
        {
            _orderRepo = repo;
            _logger = logger;
            _consumer = consumer;
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("RabbitMQ Consumer Worker starting at: {time}", DateTimeOffset.Now);

            // Start consumer
            _consumer.OnOrderRecieved += async (order) =>
            {
                await _orderRepo.UpdateStock(order.ProductId,order.Quantity);
            };
            _consumer.StartConsuming();
            return Task.CompletedTask;
        }
    }
}
