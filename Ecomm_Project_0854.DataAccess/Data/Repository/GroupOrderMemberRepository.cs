using Ecomm_Project_0854.Data;
using Ecomm_Project_0854.DataAccess.Data.Repository.IRepository;
using Ecomm_Project_0854.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomm_Project_0854.DataAccess.Data.Repository
{
    public class GroupOrderMemberRepository :
       Repository<GroupOrderMember>, IGroupOrderMemberRepository
    {
        private readonly ApplicationDbContext _context;

        public GroupOrderMemberRepository(ApplicationDbContext context)
            : base(context)
        {
            _context = context;
        }

        public void Update(GroupOrderMember obj)
        {
            _context.GroupOrderMembers.Update(obj);
        }
    }
}
