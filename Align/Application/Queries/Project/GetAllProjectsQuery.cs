using Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Queries.Project
{
    public class GetAllProjectsQuery : IRequest<IEnumerable<Domain.Entities.Project>>
    {
        public class GetAllProjectsQueryHandler : IRequestHandler<GetAllProjectsQuery, IEnumerable<Domain.Entities.Project>>
        {
            private readonly IApplicationDbContext _context;
            public GetAllProjectsQueryHandler(IApplicationDbContext context)
            {
                _context = context;
            }
            public async Task<IEnumerable<Domain.Entities.Project>> Handle(GetAllProjectsQuery query, CancellationToken cancellationToken)
            {
                var projectList = await _context.Projects.Include(x=>x.ProjectSliderPictures).ToListAsync(cancellationToken: cancellationToken);
                return projectList.AsReadOnly();
            }
        }
    }
}
