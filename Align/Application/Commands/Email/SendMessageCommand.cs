using Application.Interfaces;
using Domain.Entities;
using MailKit.Net.Smtp;
using MediatR;
using Microsoft.AspNetCore.Http;
using MimeKit;

namespace Application.Commands.Email;

public class SendMessageCommand : IRequest
{
    public string From { get; set; }
    public string Name { get; set; }
    public string Subject { get; set; }
    public string Content { get; set; }

    public class SendMessageCommandHandler : IRequestHandler<SendMessageCommand>
    {
        private readonly EmailConfiguration _emailConfig;


        public SendMessageCommandHandler(EmailConfiguration emailConfig)
        {
            _emailConfig = emailConfig;
        }

        public async Task<Unit> Handle(SendMessageCommand command, CancellationToken cancellationToken)
        {
            var message = new Message( _emailConfig.UserName,  command.Subject,
                $" We have message from {command.From} \n{command.Name} said:\n  {command.Content}");

            var mailMessage = CreateEmailMessage(message);

            await SendAsync(mailMessage);

            return Unit.Value;
        }


        private MimeMessage CreateEmailMessage(Message message)
        {
            var emailMessage = new MimeMessage();

            emailMessage.From.Add(message.From);
            emailMessage.To.Add(new MailboxAddress("Admin", _emailConfig.To));
            emailMessage.Subject = message.Subject;

            var bodyBuilder = new BodyBuilder { HtmlBody = $"<h2 style='color:black;'>{message.Content}</h2>"};

            emailMessage.Body = bodyBuilder.ToMessageBody();
            return emailMessage;
        }
        private async Task SendAsync(MimeMessage mailMessage)
        {
            using var client = new SmtpClient();
            try
            {
                await client.ConnectAsync(_emailConfig.SmtpServer, _emailConfig.Port, true);
                client.AuthenticationMechanisms.Remove("XOAUTH2");
                await client.AuthenticateAsync(_emailConfig.UserName, _emailConfig.Password);

                await client.SendAsync(mailMessage);
            }
            catch
            {
                throw new Exception("خطا در ارسال ایمیل");
            }
            finally
            {
                await client.DisconnectAsync(true);
                client.Dispose();
            }
        }
    }
}