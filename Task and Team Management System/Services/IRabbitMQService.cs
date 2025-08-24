using Task_and_Team_Management_System.CQRS.Messages;

namespace Task_and_Team_Management_System.Services
{
    public interface IRabbitMQService
    {
        void PublishMessage<T>(T message, string routingKey) where T : class;
        void PublishTaskCreated(TaskCreatedMessage message);
        void PublishTaskUpdated(TaskUpdatedMessage message);
        void PublishTaskStatusChanged(TaskStatusChangedMessage message);
        void Dispose();
    }
}
