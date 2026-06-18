using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomm_Project_0854.DataAccess.Data.Repository.IRepository
{
    public interface IUnitOfWork
    {
        ICategoryRepository Category { get; }
        ICoverTypeRepository CoverType { get; }
        IProductRepository Product { get; }
        ICompanyRepository Company { get; }
        IApplicationUserRepository ApplicationUser { get; }
        IShoppingCartRepository ShoppingCart { get; }
        IOrderHeaderRepository OrderHeader { get; }
        IOrderDetailRepository OrderDetail { get; }
        IAddressRepository Address { get; }

        IGroupOrderRepository GroupOrder { get; }

        IGroupOrderMemberRepository GroupOrderMember { get; }

        IGroupCartItemRepository GroupCartItem { get; }
        ISharedCartInvitationRepository SharedCartInvitation { get; }
        void Save();
    }
}
