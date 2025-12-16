using Application.Commands.Person;
using Application.Commands.Project;
using Application.Commands.User;
using Domain.Entities;

namespace Application.Mappers
{
    public static class CommandToModelMapper
    {
        #region Project

        public static Project ToModel(this CreateProjectCommand command)
        {
            return new Project(command.Title, command.About, command.ProjectSliderPictures.ToModel());
        }

        public static List<ProjectSliderPicture> ToModel(this List<ProjectSliderPictureCommand> commands)
        {
            var sliderPictures = new List<ProjectSliderPicture>();

            commands.ForEach(c => sliderPictures.Add(new ProjectSliderPicture(c.Attachment)));
            return sliderPictures;
        }

        #endregion

        #region User

        public static IdentityUser ToModel(this RegisterCommand command)
        {
            return new IdentityUser(command.Password, command.UserName, command.Email,command.PhoneNumber);
        }


        #endregion


        #region Person

        public static Person ToModel(this CreatePersonCommand command)
        {
            return new Person(command.Name, command.Bio, command.ProfilePicture, command.Position, command.Email);
        }

        #endregion



    }
}
