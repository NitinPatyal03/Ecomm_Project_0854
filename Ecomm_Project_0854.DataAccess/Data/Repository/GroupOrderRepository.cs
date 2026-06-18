using Ecomm_Project_0854.Data;
using Ecomm_Project_0854.DataAccess.Data.Repository.IRepository;
using Ecomm_Project_0854.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomm_Project_0854.DataAccess.Data.Repository
{
    public class GroupOrderRepository :
        Repository<GroupOrder>, IGroupOrderRepository
    {
        private readonly ApplicationDbContext _context;

        public GroupOrderRepository(ApplicationDbContext context)
            : base(context)
        {
            _context = context;
        }

        public void Update(GroupOrder obj)
        {
            _context.GroupOrders.Update(obj);
        }
    }
}
