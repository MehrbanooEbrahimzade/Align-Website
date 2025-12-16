using Application.Dtos;
using Application.Interfaces;
using Application.Tools;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Queries.AboutUs;

public class ShowAboutUsQuery : IRequest<Domain.Entities.AboutUs>
{
    public class ShowAboutUsQueryHandler : IRequestHandler<ShowAboutUsQuery, Domain.Entities.AboutUs>
    {
        private readonly IApplicationDbContext _context;

        public ShowAboutUsQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Domain.Entities.AboutUs> Handle(ShowAboutUsQuery query,
            CancellationToken cancellationToken)
        {
            var aboutUs = await _context.AboutUs.SingleOrDefaultAsync(cancellationToken: cancellationToken);

            aboutUs.IsNull();

            return aboutUs;
        }
    }
}