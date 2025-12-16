using Application.Commands.Project;
using Application.Interfaces;
using Application.Mappers;
using Application.Tools;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Commands.AboutUs;

public class UpdateAboutUsCommand : IRequest<Guid>
{
    public Guid Id { get; set; }
    public string AboutAlign { get; set; }
    public string AboutTeam { get; set; }
    public string LinkedIn { get; set; }
    public string Telegram { get; set; }
    public string Email { get; set; }

    public class UpdateAboutUsCommandHandler : IRequestHandler<UpdateAboutUsCommand, Guid>
    {
        private readonly IApplicationDbContext _context;

        public UpdateAboutUsCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> Handle(UpdateAboutUsCommand command, CancellationToken cancellationToken)
        {
            var aboutUs = await _context.AboutUs.SingleOrDefaultAsync(cancellationToken: cancellationToken);

            if (aboutUs is null)
            {
                aboutUs = new Domain.Entities.AboutUs(command.AboutAlign, command.AboutTeam, command.LinkedIn,
                    command.Telegram, command.Email);
                _context.AboutUs.Add(aboutUs);
            }
            else
                aboutUs.UpdateAboutUs(command.AboutAlign, command.AboutTeam, command.LinkedIn,
                    command.Telegram, command.Email);

            await _context.SaveChangesAsync();

            return aboutUs.Id;
        }
    }
}