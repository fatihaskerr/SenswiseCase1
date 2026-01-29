using Microsoft.EntityFrameworkCore;
using SenswiseCase1.Application.Users.Commands;
using SenswiseCase1.Persistence;

namespace SenswiseCase1.Application.Users.Handlers
{
    public class UpdateUserCommandHandler
    {
        private readonly AppDbContext _context;

        public UpdateUserCommandHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(UpdateUserCommand command)
        {
            // DB'de kullanıcı var mı kontrol et
            var user = await _context.Users.FindAsync(command.Id);
            if (user == null)
                return false; // kullanıcı yok

            // Email başka kullanıcıda var mı kontrol
            var emailExists = await _context.Users
                .AnyAsync(u => u.Email.ToLower() == command.Email.ToLower() && u.Id != command.Id);
            if (emailExists)
                throw new Exception("Bu email başka bir kullanıcıya ait.");

            user.Ad = command.Ad;
            user.Soyad = command.Soyad;
            user.Email = command.Email;
            user.Adres = command.Adres;

            await _context.SaveChangesAsync();
            return true; // güncellendi
        }
    }

}
