using Microsoft.AspNetCore.Http;
using MimeKit;

namespace Domain.Entities
{
    public class Message
    {
        public MailboxAddress From { get; set; }
        public string Subject { get; set; }
        public string Content { get; set; }
        public DateTime SubmitDate { get; set; }

        public Message(string from, string subject, string content)
        {
            SubmitDate = DateTime.Now;
            From = new MailboxAddress("AlignSite", from);
            Subject = subject;
            Content = content;
        }
    }
}
