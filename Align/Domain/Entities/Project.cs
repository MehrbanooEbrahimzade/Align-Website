namespace Domain.Entities
{
    public class Project
    {
        public Project() { }

        public Project(string title, string about, List<ProjectSliderPicture> projectSliderPictures)
        {
            Id = Guid.NewGuid();
            Title = title;
            About = about;
            ProjectSliderPictures = projectSliderPictures;
        }
        public Guid Id { get; private set; }
        public string Title { get; private set; }
        public string About { get; private set; }
        public List<ProjectSliderPicture> ProjectSliderPictures { get; private set; }


        public void UpdateProject(string title, string about, List<ProjectSliderPicture> projectSliderPictures)
        {
            Title = title;
            About = about;
            ProjectSliderPictures = projectSliderPictures;
        }
    }
}
