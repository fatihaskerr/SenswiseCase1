using Microsoft.EntityFrameworkCore;
using SenswiseCase1.Domain;
using SenswiseCase1.Persistence;

namespace SenswiseCase1.Application.Users.Handlers
{
    public class GetAllUsersQueryHandler
    {
        private readonly AppDbContext _context;
        public GetAllUsersQueryHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<User>> Handle()
        {
            return await _context.Users.ToListAsync();
        }
    }
}
