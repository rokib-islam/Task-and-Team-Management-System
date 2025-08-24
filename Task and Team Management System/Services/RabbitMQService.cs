using RabbitMQ.Client;
using Newtonsoft.Json;
using Task_and_Team_Management_System.CQRS.Messages;
using Task_and_Team_Management_System.Services;

namespace Task_and_Team_Management_System.Services
{
    public class RabbitMQService : IRabbitMQService, IDisposable
    {
        private readonly IConnection _connection;
        private readonly IModel _channel;
        private readonly IFileLoggerService _logger;
        private readonly string _exchangeName = "task_management_exchange";

        public RabbitMQService(IFileLoggerService logger, IConfiguration configuration)
        {
            _logger = logger;
            
            try
            {
                var factory = new ConnectionFactory
                {
                    HostName = configuration["RabbitMQ:Host"] ?? "localhost",
                    Port = int.Parse(configuration["RabbitMQ:Port"] ?? "5672"),
                    UserName = configuration["RabbitMQ:Username"] ?? "guest",
                    Password = configuration["RabbitMQ:Password"] ?? "guest",
                    VirtualHost = configuration["RabbitMQ:VirtualHost"] ?? "/"
                };

                _connection = factory.CreateConnection();
                _channel = _connection.CreateModel();

                // Declare exchange
                _channel.ExchangeDeclare(_exchangeName, ExchangeType.Topic, durable: true, autoDelete: false);

                // Declare queues
                DeclareQueue("task_created_queue", "task.created");
                DeclareQueue("task_updated_queue", "task.updated");
                DeclareQueue("task_status_changed_queue", "task.status.changed");
                DeclareQueue("task_notifications_queue", "task.*");

                _logger.LogInformationAsync("RabbitMQ service initialized successfully").Wait();
            }
            catch (Exception ex)
            {
                _logger.LogErrorAsync($"Failed to initialize RabbitMQ service: {ex.Message}").Wait();
                throw;
            }
        }

        private void DeclareQueue(string queueName, string routingKey)
        {
            _channel.QueueDeclare(queueName, durable: true, exclusive: false, autoDelete: false);
            _channel.QueueBind(queueName, _exchangeName, routingKey);
        }

        public void PublishMessage<T>(T message, string routingKey) where T : class
        {
            try
            {
                var json = JsonConvert.SerializeObject(message);
                var body = System.Text.Encoding.UTF8.GetBytes(json);

                var properties = _channel.CreateBasicProperties();
                properties.Persistent = true;
                properties.ContentType = "application/json";
                properties.Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds());

                _channel.BasicPublish(
                    exchange: _exchangeName,
                    routingKey: routingKey,
                    basicProperties: properties,
                    body: body);

                _logger.LogInformationAsync($"Message published to RabbitMQ with routing key: {routingKey}").Wait();
            }
            catch (Exception ex)
            {
                _logger.LogErrorAsync($"Failed to publish message to RabbitMQ: {ex.Message}").Wait();
                throw;
            }
        }

        public void PublishTaskCreated(TaskCreatedMessage message)
        {
            PublishMessage(message, "task.created");
        }

        public void PublishTaskUpdated(TaskUpdatedMessage message)
        {
            PublishMessage(message, "task.updated");
        }

        public void PublishTaskStatusChanged(TaskStatusChangedMessage message)
        {
            PublishMessage(message, "task.status.changed");
        }

        public void Dispose()
        {
            try
            {
                _channel?.Close();
                _connection?.Close();
                _channel?.Dispose();
                _connection?.Dispose();
            }
            catch (Exception ex)
            {
                _logger.LogErrorAsync($"Error disposing RabbitMQ service: {ex.Message}").Wait();
            }
        }
    }
}
