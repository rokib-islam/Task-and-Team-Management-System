using MediatR;

namespace Task_and_Team_Management_System.CQRS.Commands
{
    public interface ICommand<out TResponse> : IRequest<TResponse>
    {
    }

    public interface ICommand : IRequest
    {
    }
}
