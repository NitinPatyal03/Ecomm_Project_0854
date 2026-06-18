using Ecomm_Project_0854.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomm_Project_0854.DataAccess.Data.Repository.IRepository
{
    public interface IGroupOrderMemberRepository
       : IRepository<GroupOrderMember>
    {
        void Update(GroupOrderMember obj);
    }
}
