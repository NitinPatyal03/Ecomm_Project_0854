using Ecomm_Project_0854.Data;
using Ecomm_Project_0854.DataAccess.Data.Repository.IRepository;
using Ecomm_Project_0854.Models;

namespace Ecomm_Project_0854.DataAccess.Data.Repository
{
    public class SharedCartInvitationRepository :
        Repository<SharedCartInvitation>,
        ISharedCartInvitationRepository
    {
        private readonly ApplicationDbContext _db;

        public SharedCartInvitationRepository(
            ApplicationDbContext db)
            : base(db)
        {
            _db = db;
        }

        public void Update(
            SharedCartInvitation obj)
        {
            _db.SharedCartInvitations.Update(obj);
        }
    }
}