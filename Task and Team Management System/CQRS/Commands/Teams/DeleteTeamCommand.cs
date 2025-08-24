namespace Task_and_Team_Management_System.CQRS.Commands.Teams
{
    public class DeleteTeamCommand : ICommand<bool>
    {
        public int Id { get; set; }

        public DeleteTeamCommand(int id)
        {
            Id = id;
        }
    }
}
