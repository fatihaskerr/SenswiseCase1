using Microsoft.EntityFrameworkCore;
using SenswiseCase1.Application.Users.Commands;
using SenswiseCase1.Domain;
using SenswiseCase1.Persistence;

namespace SenswiseCase1.Application.Users.Handlers
{
    public class CreateUserCommandHandler
    {
        private readonly AppDbContext _context;
        public CreateUserCommandHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task Handle(CreateUserCommand command)
        {
            //mail kontrolünü yap 
            var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Email.ToLower() == command.Email.ToLower());
            if (existingUser != null)
                throw new Exception("Bu email ile kayıtlı bir kullanıcı zaten mevcut.");
            var user = new User
            {
                Ad = command.Ad,
                Soyad = command.Soyad,
                Email = command.Email,
                Adres = command.Adres
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }
    }
}
