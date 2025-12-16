using Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Queries.Person
{
    public class GetAllPeopleQuery : IRequest<IEnumerable<Domain.Entities.Person>>
    {
        
        public class GetAllPersonsQueryHandler : IRequestHandler<GetAllPeopleQuery, IEnumerable<Domain.Entities.Person>>
        {
            private readonly IApplicationDbContext _context;
            
            public GetAllPersonsQueryHandler(IApplicationDbContext context)
            {
                _context = context;
            }

            public async Task<IEnumerable<Domain.Entities.Person>> Handle(GetAllPeopleQuery query, CancellationToken cancellationToken)
            {
                var personList = await _context.People.ToListAsync(cancellationToken: cancellationToken);
                
                return personList.AsReadOnly();
            }
        }

    }
}
