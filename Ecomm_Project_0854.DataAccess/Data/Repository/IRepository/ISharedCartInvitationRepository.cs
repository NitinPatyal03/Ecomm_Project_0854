using Ecomm_Project_0854.Models;

namespace Ecomm_Project_0854.DataAccess.Data.Repository.IRepository
{
    public interface ISharedCartInvitationRepository
        : IRepository<SharedCartInvitation>
    {
        void Update(SharedCartInvitation obj);
    }
}