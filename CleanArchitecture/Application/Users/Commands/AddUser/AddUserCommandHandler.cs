using Application.Interfaces;
using Domain.Entities;
using Domain.Repositories;
using MediatR;


namespace Application.Users.Commands.AddUser
{
    public class AddUserCommandHandler : IRequestHandler<AddUserCommand, int>
    {
        private readonly IUnitofWorks _uow;
        private readonly IUserRepository _userRepository;
        public AddUserCommandHandler(IUnitofWorks uow, IUserRepository userRepository)
        {
            _uow = uow;
            _userRepository = userRepository;
        }
        public async Task<int> Handle(AddUserCommand request, CancellationToken cancellationToken)
        {
            _userRepository.Add(new User { });
            return _uow.Save();
        }
    }
}
