using Application.Commands.Project;
using Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Application.Commands.File
{
    public class UploadFileCommand : IRequest<Guid>
    {
        public IFormFile File { get; set; }

        public class UploadFileCommandHandler : IRequestHandler<UploadFileCommand, Guid>
        {
            private readonly IApplicationDbContext _context;

            public UploadFileCommandHandler(IApplicationDbContext context)
            {
                _context = context;
            }

            public async Task<Guid> Handle(UploadFileCommand command, CancellationToken cancellationToken)
            {

                var fileName = NameGenerator(command.File.FileName, out var format);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", fileName);
                var size = command.File.Length;

                var acceptedFormats = new List<string> 
                    { "png","mp4","webp", "jpg","jpeg","jfif" };

                if (!acceptedFormats.Contains(format))
                    throw new FormatException($"فرمت های معتبر:{string.Join(" ,", acceptedFormats)} خطا\n!");

                await using (var stream = new FileStream(filePath, FileMode.Create))
                { 
                    await command.File.CopyToAsync(stream, cancellationToken);
                }

                var newFile = new Domain.Entities.File(fileName, filePath, size);

                await _context.Files.AddAsync(newFile, cancellationToken);
                await _context.SaveChangesAsync();

                return newFile.Id;
            }

            #region Private_Methods
            private string NameGenerator(string filename, out string format)
            {
                var fileArray = filename.Split(".").ToList();
                var constName = $"{fileArray[0]}MR";
                var randomNumber = new Random().Next(100, 100000).ToString();
                format = fileArray.Last().ToLowerInvariant();

                return constName + randomNumber + "." + format;
            }
            #endregion
        }
    }
}