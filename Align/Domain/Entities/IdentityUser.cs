namespace Domain.Entities
{
    public class IdentityUser
    {
        public IdentityUser(string password, string userName, string email, string phoneNumber)
        {
            Id = Guid.NewGuid();
            Password = password;
            UserName = userName;
            Email = email;
            PhoneNumber = phoneNumber;
        }

        public Guid Id { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public string Password { get; set; }

        public string UserName { get; set; }

        private IdentityUser() { }
    }
}
