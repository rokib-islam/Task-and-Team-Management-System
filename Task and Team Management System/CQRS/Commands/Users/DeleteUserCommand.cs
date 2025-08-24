namespace Task_and_Team_Management_System.CQRS.Commands.Users
{
    public class DeleteUserCommand : ICommand<bool>
    {
        public int Id { get; set; }

        public DeleteUserCommand(int id)
        {
            Id = id;
        }
    }
}
