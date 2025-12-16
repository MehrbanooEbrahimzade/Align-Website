using Application.Interfaces;
using Application.Tools;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Queries.Project
{
    public class GetProjectByIdQuery : IRequest<Domain.Entities.Project>
    {
        public Guid Id { get; set; }

        public class GetProjectByIdQueryHandler : IRequestHandler<GetProjectByIdQuery, Domain.Entities.Project>
        {
            private readonly IApplicationDbContext _context;

            public GetProjectByIdQueryHandler(IApplicationDbContext context)
            {
                _context = context;
            }

            public async Task<Domain.Entities.Project> Handle(GetProjectByIdQuery query, CancellationToken cancellationToken)
            {
                var project = await _context.Projects.Include(x => x.ProjectSliderPictures).FirstOrDefaultAsync(p => p.Id == query.Id,
                        cancellationToken: cancellationToken);
                project.IsNull();
                return project;
            }
        }
    }
}
