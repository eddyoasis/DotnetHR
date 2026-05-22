using HRAdmin.Data;
using HRAdmin.Models.EmailGroups;

namespace HRAdmin.Repositories
{
    public interface IEmailGroupRepository : IGenericRepository<EmailGroup>
    {
    }

    public class EmailGroupRepository
        (ApplicationDbContext _context) : GenericRepository<EmailGroup>(_context), IEmailGroupRepository
    {
    }
}
