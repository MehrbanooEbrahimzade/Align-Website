using Application.Commands.Project;
using Application.Interfaces;
using Application.Mappers;
using Application.Tools;
using MediatR;

namespace Application.Commands.File;

public class DeleteFileByIdCommand : IRequest
{
    public Guid Id { get; set; }

    public class DeleteFileByIdCommandHandler : IRequestHandler<DeleteFileByIdCommand>
    {
        private readonly IApplicationDbContext _context;

        public DeleteFileByIdCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(DeleteFileByIdCommand command, CancellationToken cancellationToken)
        {
            var myFile = _context.Files.SingleOrDefault(x => x.Id == command.Id);
            myFile.IsNull();
            _context.Files.Remove(myFile);
            System.IO.File.Delete(myFile.FilePath);

            await _context.SaveChangesAsync();

            return await Task.FromResult(Unit.Value);

        }

    }
}