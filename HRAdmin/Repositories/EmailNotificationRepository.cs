using Microsoft.EntityFrameworkCore;
using HRAdmin.Data;
using HRAdmin.Models.EmailNotifications;

namespace HRAdmin.Repositories
{
    public interface IEmailNotificationRepository
    {
        Task<IEnumerable<EmailNotification>> GetAllAsync();
        IQueryable<EmailNotification> GetAllQueryable();
        Task<EmailNotification?> GetByIdAsync(int id);
        Task AddAsync(EmailNotification emailNotification);
        Task Update(EmailNotification emailNotification);
        Task Delete(EmailNotification emailNotification);
    }

    public class EmailNotificationRepository(ApplicationDbContext _context) : IEmailNotificationRepository
    {
        public async Task<IEnumerable<EmailNotification>> GetAllAsync() =>
            await _context.EmailNotifications.ToListAsync();

        public IQueryable<EmailNotification> GetAllQueryable()
        {
            return _context.EmailNotifications
                .AsQueryable()
                .AsNoTracking();
        }

        public async Task<EmailNotification?> GetByIdAsync(int id) =>
            await _context.EmailNotifications.FindAsync(id);

        public async Task AddAsync(EmailNotification entity)
        {
            await _context.EmailNotifications.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task Update(EmailNotification entity)
        {
            _context.EmailNotifications.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(EmailNotification entity)
        {
            _context.EmailNotifications.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
