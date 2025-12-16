using Application.Commands.File;
using Application.Dtos;
using Application.Interfaces;
using Application.Queries.File;
using Application.Tools;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;

namespace Align.Controllers;

public class FilesController : BaseApiController
{
    private readonly IApplicationDbContext _context;
    public FilesController(IApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<Guid> Upload([FromForm] UploadFileCommand command)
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
            await command.File.CopyToAsync(stream);
        }

        var newFile = new Domain.Entities.File(fileName, filePath, size);

        await _context.Files.AddAsync(newFile);
        await _context.SaveChangesAsync();

        return newFile.Id;
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Download(Guid id)
    {
        var myFile = await _context.Files.FindAsync(id);
        myFile.IsNull();

        var memoryStream = new MemoryStream();

        await using (var stream = new FileStream(myFile.FilePath, FileMode.Open))
        {
            await stream.CopyToAsync(memoryStream);
        }
        memoryStream.Position = 0;
        
        var mimeType = FileFormat.GetMimeType(myFile.Name.Split('.').Last());

        return File(memoryStream, mimeType, myFile.Name);
    }


    [Authorize]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        return Ok(await Mediator.Send(new DeleteFileByIdCommand { Id = id }));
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