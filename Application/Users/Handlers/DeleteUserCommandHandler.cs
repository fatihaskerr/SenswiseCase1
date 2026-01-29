using SenswiseCase1.Application.Users.Commands;
using SenswiseCase1.Persistence;

namespace SenswiseCase1.Application.Users.Handlers
{
    public class DeleteUserCommandHandler
    {
        private readonly AppDbContext _context;

        public DeleteUserCommandHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(DeleteUserCommand command)
        {
            var user = await _context.Users.FindAsync(command.Id);
            if (user == null)
                return false; // kullanıcı yok

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true; // silindi
        }
    }
}
