using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Newtonsoft.Json;
using Task_and_Team_Management_System.CQRS.Messages;
using Task_and_Team_Management_System.Services;

namespace Task_and_Team_Management_System.Services
{
    public class RabbitMQConsumerService : BackgroundService
    {
        private readonly IConnection _connection;
        private readonly IModel _channel;
        private readonly IFileLoggerService _logger;
        private readonly string _exchangeName = "task_management_exchange";

        public RabbitMQConsumerService(IFileLoggerService logger, IConfiguration configuration)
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

                // Declare queues for consuming
                _channel.QueueDeclare("task_created_queue", durable: true, exclusive: false, autoDelete: false);
                _channel.QueueDeclare("task_updated_queue", durable: true, exclusive: false, autoDelete: false);
                _channel.QueueDeclare("task_status_changed_queue", durable: true, exclusive: false, autoDelete: false);
                _channel.QueueDeclare("task_notifications_queue", durable: true, exclusive: false, autoDelete: false);

                // Bind queues to exchange
                _channel.QueueBind("task_created_queue", _exchangeName, "task.created");
                _channel.QueueBind("task_updated_queue", _exchangeName, "task.updated");
                _channel.QueueBind("task_status_changed_queue", _exchangeName, "task.status.changed");
                _channel.QueueBind("task_notifications_queue", _exchangeName, "task.*");

                _logger.LogInformationAsync("RabbitMQ consumer service initialized successfully").Wait();
            }
            catch (Exception ex)
            {
                _logger.LogErrorAsync($"Failed to initialize RabbitMQ consumer service: {ex.Message}").Wait();
                throw;
            }
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Set up consumer for task created messages
            var taskCreatedConsumer = new EventingBasicConsumer(_channel);
            taskCreatedConsumer.Received += async (model, ea) =>
            {
                try
                {
                    var body = ea.Body.ToArray();
                    var message = System.Text.Encoding.UTF8.GetString(body);
                    var taskCreatedMessage = JsonConvert.DeserializeObject<TaskCreatedMessage>(message);

                    await _logger.LogInformationAsync($"Received task created message: Task ID {taskCreatedMessage?.TaskId}, Title: {taskCreatedMessage?.Title}");
                    
                    // Here you can add business logic like:
                    // - Send notifications to team members
                    // - Update dashboards
                    // - Send emails
                    // - Log to external systems

                    _channel.BasicAck(ea.DeliveryTag, false);
                }
                catch (Exception ex)
                {
                    await _logger.LogErrorAsync($"Error processing task created message: {ex.Message}");
                    _channel.BasicNack(ea.DeliveryTag, false, true); // Reject and requeue
                }
            };

            // Set up consumer for task updated messages
            var taskUpdatedConsumer = new EventingBasicConsumer(_channel);
            taskUpdatedConsumer.Received += async (model, ea) =>
            {
                try
                {
                    var body = ea.Body.ToArray();
                    var message = System.Text.Encoding.UTF8.GetString(body);
                    var taskUpdatedMessage = JsonConvert.DeserializeObject<TaskUpdatedMessage>(message);

                    await _logger.LogInformationAsync($"Received task updated message: Task ID {taskUpdatedMessage?.TaskId}, Title: {taskUpdatedMessage?.Title}, Updated by: {taskUpdatedMessage?.UpdatedBy}");
                    
                    // Here you can add business logic like:
                    // - Send notifications to stakeholders
                    // - Update audit logs
                    // - Trigger workflows

                    _channel.BasicAck(ea.DeliveryTag, false);
                }
                catch (Exception ex)
                {
                    await _logger.LogErrorAsync($"Error processing task updated message: {ex.Message}");
                    _channel.BasicNack(ea.DeliveryTag, false, true); // Reject and requeue
                }
            };

            // Set up consumer for task status changed messages
            var taskStatusChangedConsumer = new EventingBasicConsumer(_channel);
            taskStatusChangedConsumer.Received += async (model, ea) =>
            {
                try
                {
                    var body = ea.Body.ToArray();
                    var message = System.Text.Encoding.UTF8.GetString(body);
                    var taskStatusChangedMessage = JsonConvert.DeserializeObject<TaskStatusChangedMessage>(message);

                    await _logger.LogInformationAsync($"Received task status changed message: Task ID {taskStatusChangedMessage?.TaskId}, Status changed from {taskStatusChangedMessage?.OldStatus} to {taskStatusChangedMessage?.NewStatus}, Changed by: {taskStatusChangedMessage?.ChangedBy}");
                    
                    // Here you can add business logic like:
                    // - Send completion notifications
                    // - Update project progress
                    // - Trigger next phase workflows
                    // - Send congratulations emails

                    _channel.BasicAck(ea.DeliveryTag, false);
                }
                catch (Exception ex)
                {
                    await _logger.LogErrorAsync($"Error processing task status changed message: {ex.Message}");
                    _channel.BasicNack(ea.DeliveryTag, false, true); // Reject and requeue
                }
            };

            // Start consuming from all queues
            _channel.BasicConsume(queue: "task_created_queue", autoAck: false, consumer: taskCreatedConsumer);
            _channel.BasicConsume(queue: "task_updated_queue", autoAck: false, consumer: taskUpdatedConsumer);
            _channel.BasicConsume(queue: "task_status_changed_queue", autoAck: false, consumer: taskStatusChangedConsumer);

            return Task.CompletedTask;
        }

        public override void Dispose()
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
                _logger.LogErrorAsync($"Error disposing RabbitMQ consumer service: {ex.Message}").Wait();
            }
            base.Dispose();
        }
    }
}
