using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Ecomm_Project_0854.Models.ViewModels
{
    public class ShoppingCartVM
    {
        public IEnumerable<ShoppingCart> ListCart {  get; set; }
        public OrderHeader OrderHeader { get; set; }
        public List<Address> AddressList { get; set; }
    }
}
