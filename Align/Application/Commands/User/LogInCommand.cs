using Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Application.Commands.User
{
    public class LogInCommand : IRequest<string>
    {
        public string Email { get; set; }

        public string Password { get; set; }

        public class LoginCommandHandler : IRequestHandler<LogInCommand, string>
        {
            private readonly IApplicationDbContext _context;
            public IConfiguration _configuration;

            public LoginCommandHandler(IConfiguration configuration, IApplicationDbContext context)
            {
                _context = context;
                _configuration = configuration;
            }

            public async Task<string> Handle(LogInCommand command, CancellationToken cancellationToken)
            {
                if (command != null && command.Email != null && command.Password != null)
                {
                    var user = await GetUser(command.Email, command.Password);

                    if (user != null)
                    {
                        var claims = new[] {
                        new Claim(JwtRegisteredClaimNames.Sub, _configuration["Jwt:Subject"]),
                        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                        new Claim(JwtRegisteredClaimNames.Iat, DateTime.UtcNow.ToString()),
                        new Claim("UserId", user.Id.ToString()),
                        new Claim("UserName", user.UserName),
                        new Claim("Email", user.Email)
                    };

                        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
                        var signIn = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
                        var token = new JwtSecurityToken(
                            _configuration["Jwt:Issuer"],
                            _configuration["Jwt:Audience"],
                            claims,
                            expires: DateTime.UtcNow.AddMinutes(10),
                            signingCredentials: signIn);

                        return new JwtSecurityTokenHandler().WriteToken(token);
                    }
                    else
                    {
                        return null;
                    }
                }
                else
                {
                    return null;
                }
            }

            private async Task<Domain.Entities.IdentityUser> GetUser(string email, string password)
            {
                return await _context.Users.FirstOrDefaultAsync(u => u.Email == email && u.Password == password);
            }

        }

    }
}
