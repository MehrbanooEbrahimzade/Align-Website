using Application.Interfaces;
using Application.Tools;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Commands.Person
{
    public class UpdatePersonCommand : IRequest<Guid>
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Position { get; set; }
        public string Bio { get; set; }
        public Guid ProfilePicture { get; set; } = Guid.Empty;
        public string Email { get; set; }
        //public string LinkedIn { get; set; }
        //public string Company { get; set; }

        public class UpdatePersonCommandHandler : IRequestHandler<UpdatePersonCommand, Guid>
        {
            private readonly IApplicationDbContext _context;

            public UpdatePersonCommandHandler(IApplicationDbContext context)
            {
                _context = context;
            }

            public async Task<Guid> Handle(UpdatePersonCommand command, CancellationToken cancellationToken)
            {
                var person = await _context.People.FirstOrDefaultAsync(a => a.Id == command.Id,
                        cancellationToken: cancellationToken);
                
                person.IsNull();

                person.UpdatePerson(command.ProfilePicture, command.Bio,command.Name,command.Position,command.Email);

                await _context.SaveChangesAsync();

                return person.Id;
            }
        }

    }
}
