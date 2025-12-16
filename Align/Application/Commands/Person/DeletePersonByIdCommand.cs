using Application.Interfaces;
using Application.Tools;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Commands.Person
{
    public class DeletePersonByIdCommand : IRequest<Guid>
    {
        public Guid Id { get; set; }
    }

    public class DeletePersonCommandHandler : IRequestHandler<DeletePersonByIdCommand, Guid>
    {
        private readonly IApplicationDbContext _context;

        public DeletePersonCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> Handle(DeletePersonByIdCommand command, CancellationToken cancellationToken)
        {
            var person = await _context.People.FirstOrDefaultAsync(p => p.Id == command.Id,
                                    cancellationToken: cancellationToken);
            
            person.IsNull();

            _context.People.Remove(person);
            
            await _context.SaveChangesAsync();
            
            return person.Id;
        }
    }
}
