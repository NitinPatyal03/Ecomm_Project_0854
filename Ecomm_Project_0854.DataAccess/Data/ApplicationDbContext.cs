using Ecomm_Project_0854.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Ecomm_Project_0854.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<CoverType> CoverTypes { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<ShoppingCart> ShoppingCarts { get; set; }
        public DbSet<OrderHeader> OrderHeaders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<Address> Address { get; set; }

        public DbSet<GroupOrder> GroupOrders { get; set; }
        public DbSet<GroupOrderMember> GroupOrderMembers { get; set; }
        public DbSet<GroupCartItem> GroupCartItems { get; set; }

        public DbSet<SharedCartInvitation>
    SharedCartInvitations
        { get; set; }
    }
}
