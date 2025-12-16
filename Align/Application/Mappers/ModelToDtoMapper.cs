using Application.Dtos.Project;
using Domain.Entities;

namespace Application.Mappers
{
    public  static class ModelToDtoMapper
    {
        public static List<ProjectSliderPictureDto> ToDto(this List<ProjectSliderPicture> sliderPicture)
        {
            return sliderPicture.Select(sp => new ProjectSliderPictureDto
            {
                Attachment = sp.Attachment,
                Id = sp.Id
            }).ToList();
        }

        public static ShowProjectDto ToDto(this Project project)
        {
            return new ShowProjectDto()
            {
                Id = project.Id,
                Title = project.Title,
                About = project.About,
                ProjectSliderPictures = project.ProjectSliderPictures.ToDto()
            };
        }

        public static List<ShowProjectDto> ToDto(this List<Project> projects)
        {
            return projects.Select(p => new ShowProjectDto
            {
                Id = p.Id,
                Title = p.Title,
                About = p.About,
                ProjectSliderPictures = p.ProjectSliderPictures.ToDto()
            }).ToList();
        }
    }
}
