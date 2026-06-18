using Ecomm_Project_0854.Data;
using Ecomm_Project_0854.DataAccess.Data.Repository.IRepository;
using Ecomm_Project_0854.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomm_Project_0854.DataAccess.Data.Repository
{
    public class AddressRepository : Repository<Address>, IAddressRepository
    {
        private ApplicationDbContext _context;

        public AddressRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
