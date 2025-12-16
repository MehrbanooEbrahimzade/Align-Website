using MediatR;

namespace Application.Commands.Project
{
    public class ProjectSliderPictureCommand : IRequest<Guid>
    {
        public Guid Attachment { get; set; }
    }
}