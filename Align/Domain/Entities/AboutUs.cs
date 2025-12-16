namespace Domain.Entities
{
    public class AboutUs
    {
        public AboutUs() {}
        public AboutUs(string aboutAlign, string aboutTeam, string linkedIn, string telegram, string email)
        {
            Id = Guid.NewGuid();
            AboutAlign = aboutAlign;
            AboutTeam = aboutTeam;
            LinkedIn = linkedIn;
            Telegram = telegram;
            Email = email;
        }

        public Guid Id { get;private set; }
        public string AboutAlign { get;private set; }
        public string AboutTeam { get;private set; }
        public string LinkedIn { get; private set; }
        public string Telegram { get; private set; }
        public string Email { get; private set; }
        public void UpdateAboutUs(string aboutAlign, string aboutTeam, string linkedIn, string telegram, string email)
        {
            AboutAlign = aboutAlign;
            AboutTeam = aboutTeam;
            LinkedIn = linkedIn;
            Telegram = telegram;
            Email = email;
        }
    }
}
