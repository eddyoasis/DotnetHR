using HRAdmin.Data;
using HRAdmin.Models;
using HRAdmin.Models.AuditLogs;

namespace HRAdmin.Repositories
{
    public interface IAuditLogRepository : IGenericRepository<AuditLog>
    {
    }

    public class AuditLogRepository
        (ApplicationDbContext _context) : GenericRepository<AuditLog>(_context), IAuditLogRepository
    {
    }
}
