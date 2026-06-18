using Ecomm_Project_0854.Data;
using Ecomm_Project_0854.DataAccess.Data.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomm_Project_0854.DataAccess.Data.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public ICategoryRepository Category { get; private set; }
        public ICoverTypeRepository CoverType { get; private set; }
        public IProductRepository Product { get; private set; }
        public ICompanyRepository Company { get; private set; }
        public IApplicationUserRepository ApplicationUser { get; private set; }
        public IOrderHeaderRepository OrderHeader { get; private set; }
        public IOrderDetailRepository OrderDetail { get; private set; }
        public IShoppingCartRepository ShoppingCart { get; private set; }
        public IAddressRepository Address { get; private set; }
        public IGroupOrderRepository GroupOrder { get; private set; }
        public IGroupOrderMemberRepository GroupOrderMember { get; private set; }
        public IGroupCartItemRepository GroupCartItem { get; private set; }
        public ISharedCartInvitationRepository SharedCartInvitation { get; private set; }

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            Category = new CategoryRepository(context);
            CoverType = new CoverTypeRepository(context);
            Product = new ProductRepository(context);
            Company = new CompanyRepository(context);
            ApplicationUser = new ApplicationUserRepository(context);
            OrderHeader = new OrderHeaderRepository(context);   
            OrderDetail = new OrderDetailRepository(context);
            ShoppingCart = new ShoppingCartRepository(context);
            Address = new AddressRepository(context);
            GroupOrder = new GroupOrderRepository(context);
            GroupOrderMember = new GroupOrderMemberRepository(context);
            GroupCartItem = new GroupCartItemRepository(context);
            SharedCartInvitation = new SharedCartInvitationRepository(context);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
