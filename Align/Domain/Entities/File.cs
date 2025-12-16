namespace Domain.Entities
{
    public class File
    {
        public File() { }

        public File(string name, string filePath, long size)
        {
            Id = Guid.NewGuid();
            Name = name;
            FilePath = filePath;
            Size = size;
            AddedTime = DateTime.Now;
        }

        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public string FilePath { get; private set; }
        public long Size { get; private set; }
        public DateTime AddedTime { get; private set; }

    }
}
