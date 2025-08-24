# RabbitMQ Implementation for Task Management System

This document describes the RabbitMQ implementation for handling task-related events in the Task and Team Management System.

## Overview

RabbitMQ is implemented to handle asynchronous messaging for task operations, providing a robust way to:
- Notify other systems about task events
- Handle task status changes
- Enable event-driven architecture
- Support microservices communication

## Architecture

### Exchange and Queues

The system uses a **Topic Exchange** named `task_management_exchange` with the following routing keys and queues:

- **`task.created`** → `task_created_queue`
- **`task.updated`** → `task_updated_queue`
- **`task.status.changed`** → `task_status_changed_queue`
- **`task.*`** → `task_notifications_queue` (receives all task events)

### Message Types

1. **TaskCreatedMessage**: Published when a new task is created
2. **TaskUpdatedMessage**: Published when a task is updated
3. **TaskStatusChangedMessage**: Published when task status changes

## Configuration

### appsettings.json

```json
{
  "RabbitMQ": {
    "Host": "localhost",
    "Port": 5672,
    "Username": "guest",
    "Password": "guest",
    "VirtualHost": "/"
  }
}
```

### Environment Variables

You can override these settings using environment variables:
- `RabbitMQ__Host`
- `RabbitMQ__Port`
- `RabbitMQ__Username`
- `RabbitMQ__Password`
- `RabbitMQ__VirtualHost`

## Services

### IRabbitMQService

Interface for publishing messages to RabbitMQ:

```csharp
public interface IRabbitMQService
{
    void PublishMessage<T>(T message, string routingKey) where T : class;
    void PublishTaskCreated(TaskCreatedMessage message);
    void PublishTaskUpdated(TaskUpdatedMessage message);
    void PublishTaskStatusChanged(TaskStatusChangedMessage message);
    void Dispose();
}
```

### RabbitMQService

Implementation that handles:
- Connection management
- Exchange and queue declaration
- Message publishing
- Error handling and logging

### RabbitMQConsumerService

Background service that consumes messages from all queues and logs them. This service demonstrates how to:
- Consume messages from RabbitMQ
- Handle different message types
- Implement proper error handling
- Use acknowledgment for message processing

## Usage

### Publishing Messages

Messages are automatically published when:

1. **Creating a Task**: `CreateTaskCommandHandler` publishes `TaskCreatedMessage`
2. **Updating a Task**: `UpdateTaskCommandHandler` publishes `TaskUpdatedMessage`
3. **Status Change**: `UpdateTaskCommandHandler` publishes `TaskStatusChangedMessage` when status changes

### Message Structure

#### TaskCreatedMessage
```csharp
public class TaskCreatedMessage
{
    public int TaskId { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public TaskStatus Status { get; set; }
    public int? AssignedToId { get; set; }
    public string? AssignedToName { get; set; }
    public int CreatedById { get; set; }
    public string CreatedByName { get; set; }
    public int? TeamId { get; set; }
    public string? TeamName { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? DueDate { get; set; }
    public string Action { get; set; }
    public DateTime MessageTimestamp { get; set; }
}
```

#### TaskUpdatedMessage
```csharp
public class TaskUpdatedMessage
{
    // Similar to TaskCreatedMessage but includes:
    public DateTime UpdatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string UpdatedBy { get; set; }
}
```

#### TaskStatusChangedMessage
```csharp
public class TaskStatusChangedMessage
{
    // Similar to TaskUpdatedMessage but includes:
    public TaskStatus OldStatus { get; set; }
    public TaskStatus NewStatus { get; set; }
    public DateTime StatusChangedAt { get; set; }
    public string ChangedBy { get; set; }
}
```

## Testing

### Test Endpoints

The system includes test endpoints to verify RabbitMQ functionality:

- `POST /api/RabbitMQTest/test-task-created` - Test task created message
- `POST /api/RabbitMQTest/test-task-updated` - Test task updated message
- `POST /api/RabbitMQTest/test-task-status-changed` - Test task status changed message

### Manual Testing

1. Start your RabbitMQ server
2. Run the application
3. Use the test endpoints to send messages
4. Check the application logs for message consumption
5. Monitor RabbitMQ Management UI for message flow

## Error Handling

### Global Error Handling

The system implements comprehensive error handling:

- **Connection Failures**: Logged and thrown to prevent silent failures
- **Message Publishing Failures**: Logged but don't fail the main operation
- **Consumer Errors**: Messages are rejected and requeued for retry
- **Disposal Errors**: Logged but don't prevent cleanup

### Resilience Features

- **Persistent Messages**: Messages survive broker restarts
- **Durable Queues**: Queues survive broker restarts
- **Manual Acknowledgments**: Ensures message processing reliability
- **Error Logging**: Comprehensive logging for debugging

## Monitoring and Logging

### Logging

All RabbitMQ operations are logged using the `IFileLoggerService`:
- Connection establishment
- Message publishing
- Message consumption
- Error conditions
- Service lifecycle events

### Monitoring

Monitor the following metrics:
- Message publish rates
- Queue depths
- Consumer processing times
- Error rates
- Connection status

## Best Practices

### Message Design

1. **Immutable Messages**: Message objects should be immutable
2. **Serialization**: Use JSON for message format
3. **Versioning**: Include message versioning for future compatibility
4. **Idempotency**: Design consumers to handle duplicate messages

### Performance

1. **Connection Pooling**: Reuse connections when possible
2. **Batch Publishing**: Consider batching for high-volume scenarios
3. **Async Operations**: Use async/await for I/O operations
4. **Memory Management**: Dispose of resources properly

### Security

1. **Authentication**: Use strong credentials
2. **Network Security**: Secure network access to RabbitMQ
3. **Message Validation**: Validate messages before processing
4. **Access Control**: Limit access to RabbitMQ management

## Troubleshooting

### Common Issues

1. **Connection Refused**: Check RabbitMQ server status and network connectivity
2. **Authentication Failed**: Verify username/password in configuration
3. **Queue Not Found**: Ensure queues are properly declared
4. **Message Not Delivered**: Check routing keys and queue bindings

### Debug Steps

1. Check application logs for error messages
2. Verify RabbitMQ server is running
3. Confirm configuration values
4. Test with RabbitMQ Management UI
5. Check network connectivity and firewall settings

## Future Enhancements

### Potential Improvements

1. **Message Persistence**: Implement message persistence to database
2. **Retry Policies**: Add configurable retry policies
3. **Circuit Breaker**: Implement circuit breaker pattern
4. **Metrics Collection**: Add Prometheus/Graphite metrics
5. **Dead Letter Queues**: Handle failed message processing
6. **Message TTL**: Implement message time-to-live
7. **Priority Queues**: Support for priority-based processing

### Integration Possibilities

1. **Email Notifications**: Send emails on task events
2. **Slack Integration**: Post updates to Slack channels
3. **Webhook Support**: Call external webhooks
4. **Analytics**: Track task metrics and trends
5. **Audit Logging**: Maintain comprehensive audit trails
