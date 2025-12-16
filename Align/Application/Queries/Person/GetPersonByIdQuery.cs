using Application.Interfaces;
using Application.Tools;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Queries.Person
{
    public class GetPersonByIdQuery : IRequest<Domain.Entities.Person>
    {
        public Guid Id { get; set; }

        public class GetPersonByIdQueryHandler : IRequestHandler<GetPersonByIdQuery, Domain.Entities.Person>
        {
            private readonly IApplicationDbContext _context;

            public GetPersonByIdQueryHandler(IApplicationDbContext context)
            {
                _context = context;
            }

            public async Task<Domain.Entities.Person> Handle(GetPersonByIdQuery query, CancellationToken cancellationToken)
            {
                var person = await _context.People.FirstOrDefaultAsync(p => p.Id == query.Id,
                        cancellationToken: cancellationToken);

                person.IsNull();

                return person;
            }
        }

    }
}
