using Application.Interfaces;
using Application.Mappers;
using MediatR;

namespace Application.Commands.Person
{
    public class CreatePersonCommand : IRequest<Guid>
    {
        public string Name { get; set; }
        public string Position { get; set; }
        public string Bio { get; set; }
        public Guid ProfilePicture { get; set; }
        public string Email { get; set; }
        //public string LinkedIn { get; set; }
        //public string Company { get; set; }
    }

    public class CreatePersonCommandHandler : IRequestHandler<CreatePersonCommand , Guid>
    {
        private readonly IApplicationDbContext _context;

        public CreatePersonCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> Handle(CreatePersonCommand command, CancellationToken cancellationToken)
        {
            var person = command.ToModel();

            await _context.People.AddAsync(person);

            await _context.SaveChangesAsync();

            return person.Id;
        }
    }


}