namespace Domain.Entities
{
    public class ProjectSliderPicture
    {
        public ProjectSliderPicture() { }

        public ProjectSliderPicture(Guid attachment)
        {
            Id = Guid.NewGuid();
            Attachment = attachment;
        }
        public Guid Id { get; private set; }
        public Guid Attachment { get; private set; }
    }
}
