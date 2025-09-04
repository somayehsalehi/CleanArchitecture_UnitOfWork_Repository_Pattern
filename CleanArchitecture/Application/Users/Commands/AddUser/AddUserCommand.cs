using MediatR;

namespace Application.Users.Commands.AddUser
{
    public record AddUserCommand(string Name,string Family,string Phone):IRequest<int>
    {
    }
}
