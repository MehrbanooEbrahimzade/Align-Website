using Application.Dtos;
using Application.Interfaces;
using Application.Tools;
using Domain.Entities;
using MediatR;

namespace Application.Queries.File;

public class DownloadFileQuery : IRequest<ShowFileDto>
{
    public Guid Id { get; set; }

    public class DownloadFileQueryHandler : IRequestHandler<DownloadFileQuery, ShowFileDto>
    {
        private readonly PortSetting _portSetting;
        private readonly IApplicationDbContext _context;
        public DownloadFileQueryHandler(PortSetting portSetting, IApplicationDbContext context)
        {
            _portSetting = portSetting;
            _context = context;

        }

        public async Task<ShowFileDto> Handle(DownloadFileQuery query,
            CancellationToken cancellationToken)
        {
            var myFile = await _context.Files.FindAsync(query.Id);

            myFile.IsNull();

            var myFileDto = new ShowFileDto
            {
                Type = FileFormat.GetMimeType(myFile.Name.Split('.').Last()),
                Url = $"http://{_portSetting.Port}/" + myFile.Name
            };

            return myFileDto;
        }
    }
}