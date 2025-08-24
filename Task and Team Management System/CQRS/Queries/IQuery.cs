using MediatR;

namespace Task_and_Team_Management_System.CQRS.Queries
{
    public interface IQuery<out TResponse> : IRequest<TResponse>
    {
    }
}
