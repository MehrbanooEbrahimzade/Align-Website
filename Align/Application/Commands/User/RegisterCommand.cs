using Application.Interfaces;
using Application.Mappers;
using MediatR;

namespace Application.Commands.User
{
    public class RegisterCommand : IRequest
    {
        public Guid Id { get; set; }

        public string UserName { get; set; }

        public string Password { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public class RegisterCommandHandler : IRequestHandler<RegisterCommand>
        {
            private readonly IApplicationDbContext _context;

            public RegisterCommandHandler(IApplicationDbContext context)
            {
                _context = context;
            }

            public async Task<Unit> Handle(RegisterCommand command, CancellationToken cancellationToken)
            {
                await _context.Users.AddAsync(command.ToModel());

                await _context.SaveChangesAsync();

                return Unit.Value;
            }
        }
    }
}
