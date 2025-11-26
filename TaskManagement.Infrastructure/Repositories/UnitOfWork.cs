using TaskManagement.Infrastructure.Interfaces;

namespace TaskManagement.Infrastructure.Repositories
{
    public class UnitOfWork(AppDbContext context, IUserRepository userRepository) : IUnitOfWork
    {
        private readonly AppDbContext _context = context ?? throw new ArgumentNullException(nameof(context));

        public IUserRepository Users { get; } = userRepository ?? throw new ArgumentNullException(nameof(userRepository));

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
