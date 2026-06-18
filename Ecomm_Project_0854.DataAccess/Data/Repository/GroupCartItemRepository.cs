using Ecomm_Project_0854.Data;
using Ecomm_Project_0854.DataAccess.Data.Repository.IRepository;
using Ecomm_Project_0854.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomm_Project_0854.DataAccess.Data.Repository
{
    public class GroupCartItemRepository :
       Repository<GroupCartItem>, IGroupCartItemRepository
    {
        private readonly ApplicationDbContext _context;

        public GroupCartItemRepository(ApplicationDbContext context)
            : base(context)
        {
            _context = context;
        }

        public void Update(GroupCartItem obj)
        {
            _context.GroupCartItems.Update(obj);
        }
    }
}
