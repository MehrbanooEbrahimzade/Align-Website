namespace Domain.Entities
{
    public class Person
    {
        public Person() { }

        public Person(string name, string bio, Guid profilePicture, string position, string email)
        {
            Id = Guid.NewGuid();
            Name = name;
            ProfilePicture = profilePicture;
            Position = position;
            Bio = bio;
            Email = email;
            //LinkedIn = linkedIn;
            //Company = company;
        }

        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public string Position { get; private set; }
        public string Bio { get; private set; }
        public Guid ProfilePicture { get; private set; }
        public string Email { get; private set; }
        //public string LinkedIn { get; private set; }
        //public string Company { get; private set; }

        public void UpdatePerson(Guid profilePicture, string bio, string name, string position, string email)
        {
            ProfilePicture = (profilePicture == Guid.Empty) ? ProfilePicture : profilePicture;
            Bio = bio ?? Bio;
            Name = name ?? Name;
            Position = position ?? Position;
            Email = email ?? Email;
        }
    }
}
